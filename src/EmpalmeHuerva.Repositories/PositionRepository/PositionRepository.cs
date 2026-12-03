using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Data;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Repositories.PositionRepository;

public class PositionRepository : IPositionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PositionRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Position>> GetAllPositions()
    {
        var positions = new List<Position>();

        await using var connection = await _connectionFactory.CreateOpenConnection();
        
        string query = "SELECT Id, Name, Abbreviation FROM Positions";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            positions.Add(new Position
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Abbreviation = reader.GetString(2)
            });
        }

        return positions;
    }

    public async Task<Position?> GetPositionById(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();
        
        string query = "SELECT Id, Name, Abbreviation FROM Positions WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return new Position
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Abbreviation = reader.GetString(2)
            };
        }

        return null;
    }

    public async Task<int> CreatePosition(Position position)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();
        
        string query = "INSERT INTO Positions (Name, Abbreviation) OUTPUT INSERTED.Id VALUES (@Name, @Abbreviation)";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Name", position.Name);
        command.Parameters.AddWithValue("@Abbreviation", position.Abbreviation);

        var result = await command.ExecuteScalarAsync();
        
        return Convert.ToInt32(result);
    }

    public async Task UpdatePosition(int id, Position position)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();
        
        string query = "UPDATE Positions SET Name = @Name, Abbreviation = @Abbreviation WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Name", position.Name);
        command.Parameters.AddWithValue("@Abbreviation", position.Abbreviation);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeletePosition(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();
        
        string query = "DELETE FROM Positions WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> HasPlayers(int positionId)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();
        
        string query = "SELECT COUNT(1) FROM Players WHERE PositionId = @PositionId";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@PositionId", positionId);

        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        
        return count > 0;
    }
}