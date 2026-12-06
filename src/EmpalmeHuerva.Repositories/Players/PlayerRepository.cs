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

    public async Task<IEnumerable<Player>> GetAllPlayers()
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
                pos.Id,
                pos.Name,
                pos.Abbreviation
            FROM Players p
            INNER JOIN Positions pos ON p.PositionId = pos.Id";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            players.Add(new Player
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Nickname = reader.IsDBNull(3) ? null : reader.GetString(3),
                JerseyNumber = reader.GetInt32(4),
                IsCaptain = reader.GetBoolean(5),
                PositionId = reader.GetInt32(6),
                Position = new Position
                {
                    Id = reader.GetInt32(7),
                    Name = reader.GetString(8),
                    Abbreviation = reader.GetString(9)
                }
            });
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
                pos.Id,
                pos.Name,
                pos.Abbreviation
            FROM Players p
            INNER JOIN Positions pos ON p.PositionId = pos.Id
            WHERE p.Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Player
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Nickname = reader.IsDBNull(3) ? null : reader.GetString(3),
                JerseyNumber = reader.GetInt32(4),
                IsCaptain = reader.GetBoolean(5),
                PositionId = reader.GetInt32(6),
                Position = new Position
                {
                    Id = reader.GetInt32(7),
                    Name = reader.GetString(8),
                    Abbreviation = reader.GetString(9)
                }
            };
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
}