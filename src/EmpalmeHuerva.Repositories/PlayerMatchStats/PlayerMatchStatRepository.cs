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
                p.FirstName AS PlayerFirstName,
                p.LastName AS PlayerLastName,
                p.JerseyNumber AS PlayerJerseyNumber,
                m.Opponent AS MatchOpponent,
                m.MatchDate AS MatchDate
            FROM PlayerMatchStats pms
            INNER JOIN Players p ON pms.PlayerId = p.Id
            INNER JOIN Matches m ON pms.MatchId = m.Id";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            stats.Add(MapPlayerMatchStat(reader));
        }

        return stats;
    }

    public async Task<IEnumerable<PlayerMatchStat>> GetStatsByPlayerId(int playerId)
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
                p.FirstName AS PlayerFirstName,
                p.LastName AS PlayerLastName,
                p.JerseyNumber AS PlayerJerseyNumber,
                m.Opponent AS MatchOpponent,
                m.MatchDate AS MatchDate
            FROM PlayerMatchStats pms
            INNER JOIN Players p ON pms.PlayerId = p.Id
            INNER JOIN Matches m ON pms.MatchId = m.Id
            WHERE pms.PlayerId = @PlayerId";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@PlayerId", playerId);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            stats.Add(MapPlayerMatchStat(reader));
        }

        return stats;
    }

    public async Task<IEnumerable<PlayerMatchStat>> GetStatsByMatchId(int matchId)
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
                p.FirstName AS PlayerFirstName,
                p.LastName AS PlayerLastName,
                p.JerseyNumber AS PlayerJerseyNumber,
                m.Opponent AS MatchOpponent,
                m.MatchDate AS MatchDate
            FROM PlayerMatchStats pms
            INNER JOIN Players p ON pms.PlayerId = p.Id
            INNER JOIN Matches m ON pms.MatchId = m.Id
            WHERE pms.MatchId = @MatchId";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@MatchId", matchId);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            stats.Add(MapPlayerMatchStat(reader));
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
                p.FirstName AS PlayerFirstName,
                p.LastName AS PlayerLastName,
                p.JerseyNumber AS PlayerJerseyNumber,
                m.Opponent AS MatchOpponent,
                m.MatchDate AS MatchDate
            FROM PlayerMatchStats pms
            INNER JOIN Players p ON pms.PlayerId = p.Id
            INNER JOIN Matches m ON pms.MatchId = m.Id
            WHERE pms.Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapPlayerMatchStat(reader);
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

    private static PlayerMatchStat MapPlayerMatchStat(SqlDataReader reader)
    {
        var playerId = reader.GetInt32(reader.GetOrdinal("PlayerId"));
        var matchId = reader.GetInt32(reader.GetOrdinal("MatchId"));

        return new PlayerMatchStat
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            MinutesPlayed = reader.GetInt32(reader.GetOrdinal("MinutesPlayed")),
            Goals = reader.GetInt32(reader.GetOrdinal("Goals")),
            Assists = reader.GetInt32(reader.GetOrdinal("Assists")),
            YellowCards = reader.GetInt32(reader.GetOrdinal("YellowCards")),
            WasStarter = reader.GetBoolean(reader.GetOrdinal("WasStarter")),
            Rating = reader.GetDecimal(reader.GetOrdinal("Rating")),
            PlayerId = playerId,
            MatchId = matchId,
            Player = new Player
            {
                Id = playerId,
                FirstName = reader.GetString(reader.GetOrdinal("PlayerFirstName")),
                LastName = reader.GetString(reader.GetOrdinal("PlayerLastName")),
                JerseyNumber = reader.GetInt32(reader.GetOrdinal("PlayerJerseyNumber"))
            },
            Match = new Match
            {
                Id = matchId,
                Opponent = reader.GetString(reader.GetOrdinal("MatchOpponent")),
                MatchDate = reader.GetDateTimeOffset(reader.GetOrdinal("MatchDate"))
            }
        };
    }
}
