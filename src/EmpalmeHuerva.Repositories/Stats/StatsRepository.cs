using EmpalmeHuerva.Domain.Models;
using EmpalmeHuerva.Repositories.Data;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Repositories.Stats;

public class StatsRepository : IStatsRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StatsRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<TeamSummary> GetTeamSummary()
    {
        var summary = new TeamSummary();

        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                COUNT(*) AS MatchesPlayed,
                ISNULL(SUM(CASE WHEN GoalsFor > GoalsAgainst THEN 1 ELSE 0 END), 0) AS Wins,
                ISNULL(SUM(CASE WHEN GoalsFor = GoalsAgainst THEN 1 ELSE 0 END), 0) AS Draws,
                ISNULL(SUM(CASE WHEN GoalsFor < GoalsAgainst THEN 1 ELSE 0 END), 0) AS Losses,
                ISNULL(SUM(GoalsFor), 0) AS TotalGoalsFor,
                ISNULL(SUM(GoalsAgainst), 0) AS TotalGoalsAgainst,
                ISNULL(CAST(AVG(CAST(GoalsFor AS DECIMAL(4, 2))) AS DECIMAL(4, 2)), 0) AS AverageGoalsFor
            FROM Matches
            WHERE IsPlayed = 1";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            summary.MatchesPlayed = reader.GetInt32(reader.GetOrdinal("MatchesPlayed"));
            summary.Wins = reader.GetInt32(reader.GetOrdinal("Wins"));
            summary.Draws = reader.GetInt32(reader.GetOrdinal("Draws"));
            summary.Losses = reader.GetInt32(reader.GetOrdinal("Losses"));
            summary.TotalGoalsFor = reader.GetInt32(reader.GetOrdinal("TotalGoalsFor"));
            summary.TotalGoalsAgainst = reader.GetInt32(reader.GetOrdinal("TotalGoalsAgainst"));
            summary.AverageGoalsFor = reader.GetDecimal(reader.GetOrdinal("AverageGoalsFor"));
        }

        return summary;
    }

    public async Task<IEnumerable<PlayerRanking>> GetPlayersRanking()
    {
        var ranking = new List<PlayerRanking>();

        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                p.Id AS PlayerId,
                p.FirstName + ' ' + p.LastName AS PlayerFullName,
                COUNT(pms.Id) AS MatchesPlayed,
                ISNULL(SUM(pms.Goals), 0) AS TotalGoals,
                ISNULL(SUM(pms.Assists), 0) AS TotalAssists,
                ISNULL(CAST(AVG(pms.Rating) AS DECIMAL(4, 2)), 0) AS AverageRating
            FROM Players p
            LEFT JOIN PlayerMatchStats pms ON p.Id = pms.PlayerId
            GROUP BY p.Id, p.FirstName, p.LastName
            ORDER BY TotalGoals DESC";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            ranking.Add(new PlayerRanking
            {
                PlayerId = reader.GetInt32(reader.GetOrdinal("PlayerId")),
                PlayerFullName = reader.GetString(reader.GetOrdinal("PlayerFullName")),
                MatchesPlayed = reader.GetInt32(reader.GetOrdinal("MatchesPlayed")),
                TotalGoals = reader.GetInt32(reader.GetOrdinal("TotalGoals")),
                TotalAssists = reader.GetInt32(reader.GetOrdinal("TotalAssists")),
                AverageRating = reader.GetDecimal(reader.GetOrdinal("AverageRating"))
            });
        }

        return ranking;
    }
}
