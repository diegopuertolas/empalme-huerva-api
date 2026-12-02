using EmpalmeHuerva.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EmpalmeHuerva.Repositories.PositionRepository;

public class PositionRepository : IPositionRepository
{
    private readonly string _connectionString;

    public PositionRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
    }

    public async Task<IEnumerable<Position>> GetAllPositions()
    {
        var positions = new List<Position>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "SELECT Id, Name, Abbreviation FROM Positions";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var position = new Position
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Abbreviation = reader.GetString(2)
                        };

                        positions.Add(position);
                    }
                }
            }
        }

        return positions;
    }

    public async Task<Position?> GetPositionById(int id)
    {
        Position? position = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "SELECT Id, Name, Abbreviation FROM Positions WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        position = new Position
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Abbreviation = reader.GetString(2)
                        };
                    }
                }
            }
        }

        return position;
    }

    public async Task<int> CreatePosition(Position position)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "INSERT INTO Positions (Name, Abbreviation) OUTPUT INSERTED.Id VALUES (@Name, @Abbreviation)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", position.Name);
                command.Parameters.AddWithValue("@Abbreviation", position.Abbreviation);

                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
        }
    }

    public async Task UpdatePosition(int id, Position position)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "UPDATE Positions SET Name = @Name, Abbreviation = @Abbreviation WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Name", position.Name);
                command.Parameters.AddWithValue("@Abbreviation", position.Abbreviation);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeletePosition(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "DELETE FROM Positions WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<bool> HasPlayers(int positionId)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "SELECT COUNT(1) FROM Players WHERE PositionId = @PositionId";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PositionId", positionId);

                var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                return count > 0;
            }
        }
    }
}