using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Data;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Repositories.Players;

public class PlayerRepository : IPlayerRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PlayerRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Player>> GetAllPlayers(
        string? search = null,
        int? positionId = null,
        bool? isCaptain = null)
    {
        var players = new List<Player>();

        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                p.Id,
                p.FirstName,
                p.LastName,
                p.Nickname,
                p.JerseyNumber,
                p.IsCaptain,
                p.PositionId,
                pos.Name AS PositionName,
                pos.Abbreviation AS PositionAbbreviation
            FROM Players p
            INNER JOIN Positions pos ON p.PositionId = pos.Id
            WHERE (@Search IS NULL OR p.FirstName LIKE '%' + @Search + '%' OR p.LastName LIKE '%' + @Search + '%')
              AND (@PositionId IS NULL OR p.PositionId = @PositionId)
              AND (@IsCaptain IS NULL OR p.IsCaptain = @IsCaptain)";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);
        command.Parameters.AddWithValue("@PositionId", (object?)positionId ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsCaptain", (object?)isCaptain ?? DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            players.Add(MapPlayer(reader));
        }

        return players;
    }

    public async Task<IEnumerable<Player>> GetPlayersByPositionId(int positionId)
    {
        var players = new List<Player>();

        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                p.Id,
                p.FirstName,
                p.LastName,
                p.Nickname,
                p.JerseyNumber,
                p.IsCaptain,
                p.PositionId,
                pos.Name AS PositionName,
                pos.Abbreviation AS PositionAbbreviation
            FROM Players p
            INNER JOIN Positions pos ON p.PositionId = pos.Id
            WHERE p.PositionId = @PositionId";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@PositionId", positionId);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            players.Add(MapPlayer(reader));
        }

        return players;
    }

    public async Task<Player?> GetPlayerById(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                p.Id,
                p.FirstName,
                p.LastName,
                p.Nickname,
                p.JerseyNumber,
                p.IsCaptain,
                p.PositionId,
                pos.Name AS PositionName,
                pos.Abbreviation AS PositionAbbreviation
            FROM Players p
            INNER JOIN Positions pos ON p.PositionId = pos.Id
            WHERE p.Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapPlayer(reader);
        }

        return null;
    }

    public async Task<int> CreatePlayer(Player player)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            INSERT INTO
                Players (FirstName, LastName, Nickname, JerseyNumber, IsCaptain, PositionId)
            OUTPUT
                INSERTED.Id
            VALUES
                (@FirstName, @LastName, @Nickname, @JerseyNumber, @IsCaptain, @PositionId)";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@FirstName", player.FirstName);
        command.Parameters.AddWithValue("@LastName", player.LastName);
        command.Parameters.AddWithValue("@Nickname", (object?)player.Nickname ?? DBNull.Value);
        command.Parameters.AddWithValue("@JerseyNumber", player.JerseyNumber);
        command.Parameters.AddWithValue("@IsCaptain", player.IsCaptain);
        command.Parameters.AddWithValue("@PositionId", player.PositionId);

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task UpdatePlayer(int id, Player player)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            UPDATE
                Players
            SET
                FirstName = @FirstName,
                LastName = @LastName,
                Nickname = @Nickname,
                JerseyNumber = @JerseyNumber,
                IsCaptain = @IsCaptain,
                PositionId = @PositionId
            WHERE
                Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@FirstName", player.FirstName);
        command.Parameters.AddWithValue("@LastName", player.LastName);
        command.Parameters.AddWithValue("@Nickname", (object?)player.Nickname ?? DBNull.Value);
        command.Parameters.AddWithValue("@JerseyNumber", player.JerseyNumber);
        command.Parameters.AddWithValue("@IsCaptain", player.IsCaptain);
        command.Parameters.AddWithValue("@PositionId", player.PositionId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeletePlayer(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = "DELETE FROM Players WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await command.ExecuteNonQueryAsync();
    }

    private static Player MapPlayer(SqlDataReader reader)
    {
        var nicknameOrdinal = reader.GetOrdinal("Nickname");
        var positionId = reader.GetInt32(reader.GetOrdinal("PositionId"));

        return new Player
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
            LastName = reader.GetString(reader.GetOrdinal("LastName")),
            Nickname = reader.IsDBNull(nicknameOrdinal) ? null : reader.GetString(nicknameOrdinal),
            JerseyNumber = reader.GetInt32(reader.GetOrdinal("JerseyNumber")),
            IsCaptain = reader.GetBoolean(reader.GetOrdinal("IsCaptain")),
            PositionId = positionId,
            Position = new Position
            {
                Id = positionId,
                Name = reader.GetString(reader.GetOrdinal("PositionName")),
                Abbreviation = reader.GetString(reader.GetOrdinal("PositionAbbreviation"))
            }
        };
    }
}
