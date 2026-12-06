using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Data;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Repositories.PlayerMatchStats;

public class PlayerMatchStatRepository : IPlayerMatchStatRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PlayerMatchStatRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<PlayerMatchStat>> GetAllPlayerMatchStats()
    {
        var stats = new List<PlayerMatchStat>();

        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                pms.Id,
                pms.MinutesPlayed,
                pms.Goals,
                pms.Assists,
                pms.YellowCards,
                pms.WasStarter,
                pms.Rating,
                pms.PlayerId,
                pms.MatchId,
                p.Id,
                p.FirstName,
                p.LastName,
                p.JerseyNumber,
                m.Id,
                m.Opponent,
                m.MatchDate
            FROM PlayerMatchStats pms
            INNER JOIN Players p ON pms.PlayerId = p.Id
            INNER JOIN Matches m ON pms.MatchId = m.Id";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            stats.Add(new PlayerMatchStat
            {
                Id = reader.GetInt32(0),
                MinutesPlayed = reader.GetInt32(1),
                Goals = reader.GetInt32(2),
                Assists = reader.GetInt32(3),
                YellowCards = reader.GetInt32(4),
                WasStarter = reader.GetBoolean(5),
                Rating = reader.GetDecimal(6),
                PlayerId = reader.GetInt32(7),
                MatchId = reader.GetInt32(8),
                Player = new Player
                {
                    Id = reader.GetInt32(9),
                    FirstName = reader.GetString(10),
                    LastName = reader.GetString(11),
                    JerseyNumber = reader.GetInt32(12)
                },
                Match = new Match
                {
                    Id = reader.GetInt32(13),
                    Opponent = reader.GetString(14),
                    MatchDate = reader.GetDateTimeOffset(15)
                }
            });
        }

        return stats;
    }

    public async Task<PlayerMatchStat?> GetPlayerMatchStatById(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                pms.Id,
                pms.MinutesPlayed,
                pms.Goals,
                pms.Assists,
                pms.YellowCards,
                pms.WasStarter,
                pms.Rating,
                pms.PlayerId,
                pms.MatchId,
                p.Id,
                p.FirstName,
                p.LastName,
                p.JerseyNumber,
                m.Id,
                m.Opponent,
                m.MatchDate
            FROM PlayerMatchStats pms
            INNER JOIN Players p ON pms.PlayerId = p.Id
            INNER JOIN Matches m ON pms.MatchId = m.Id
            WHERE pms.Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new PlayerMatchStat
            {
                Id = reader.GetInt32(0),
                MinutesPlayed = reader.GetInt32(1),
                Goals = reader.GetInt32(2),
                Assists = reader.GetInt32(3),
                YellowCards = reader.GetInt32(4),
                WasStarter = reader.GetBoolean(5),
                Rating = reader.GetDecimal(6),
                PlayerId = reader.GetInt32(7),
                MatchId = reader.GetInt32(8),
                Player = new Player
                {
                    Id = reader.GetInt32(9),
                    FirstName = reader.GetString(10),
                    LastName = reader.GetString(11),
                    JerseyNumber = reader.GetInt32(12)
                },
                Match = new Match
                {
                    Id = reader.GetInt32(13),
                    Opponent = reader.GetString(14),
                    MatchDate = reader.GetDateTimeOffset(15)
                }
            };
        }

        return null;
    }

    public async Task<int> CreatePlayerMatchStat(PlayerMatchStat stat)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            INSERT INTO
                PlayerMatchStats (MinutesPlayed, Goals, Assists, YellowCards, WasStarter, Rating, PlayerId, MatchId)
            OUTPUT
                INSERTED.Id
            VALUES
                (@MinutesPlayed, @Goals, @Assists, @YellowCards, @WasStarter, @Rating, @PlayerId, @MatchId)";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@MinutesPlayed", stat.MinutesPlayed);
        command.Parameters.AddWithValue("@Goals", stat.Goals);
        command.Parameters.AddWithValue("@Assists", stat.Assists);
        command.Parameters.AddWithValue("@YellowCards", stat.YellowCards);
        command.Parameters.AddWithValue("@WasStarter", stat.WasStarter);
        command.Parameters.AddWithValue("@Rating", stat.Rating);
        command.Parameters.AddWithValue("@PlayerId", stat.PlayerId);
        command.Parameters.AddWithValue("@MatchId", stat.MatchId);

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task UpdatePlayerMatchStat(int id, PlayerMatchStat stat)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            UPDATE
                PlayerMatchStats
            SET
                MinutesPlayed = @MinutesPlayed,
                Goals = @Goals,
                Assists = @Assists,
                YellowCards = @YellowCards,
                WasStarter = @WasStarter,
                Rating = @Rating,
                PlayerId = @PlayerId,
                MatchId = @MatchId
            WHERE
                Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@MinutesPlayed", stat.MinutesPlayed);
        command.Parameters.AddWithValue("@Goals", stat.Goals);
        command.Parameters.AddWithValue("@Assists", stat.Assists);
        command.Parameters.AddWithValue("@YellowCards", stat.YellowCards);
        command.Parameters.AddWithValue("@WasStarter", stat.WasStarter);
        command.Parameters.AddWithValue("@Rating", stat.Rating);
        command.Parameters.AddWithValue("@PlayerId", stat.PlayerId);
        command.Parameters.AddWithValue("@MatchId", stat.MatchId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeletePlayerMatchStat(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = "DELETE FROM PlayerMatchStats WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await command.ExecuteNonQueryAsync();
    }
}
