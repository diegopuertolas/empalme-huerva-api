using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Data;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Repositories.Fans;

public class FanRepositoty : IFanRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public FanRepositoty(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Fan>> GetAllFans()
    {
        var fans = new List<Fan>();

        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                Id, 
                FullName,
                Email,
                MemberNumber,
                MembershipFee,
                JoinDate
            FROM Fans";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            fans.Add(new Fan
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Email = reader.GetString(2),
                MemberNumber = reader.GetInt32(3),
                MembershipFee = reader.GetDecimal(4),
                JoinDate = reader.GetDateTimeOffset(5)
            });
        }

        return fans;
    }

    public async Task<Fan?> GetFanById(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                Id, 
                FullName,
                Email,
                MemberNumber,
                MembershipFee,
                JoinDate
            FROM Fans
            WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Fan
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Email = reader.GetString(2),
                MemberNumber = reader.GetInt32(3),
                MembershipFee = reader.GetDecimal(4),
                JoinDate = reader.GetDateTimeOffset(5)
            };
        }

        return null;
    }

    public async Task<int> CreateFan(Fan fan)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            INSERT INTO
                Fans (FullName, Email, MemberNumber, MembershipFee)
            OUTPUT 
                INSERTED.Id
            VALUES
                (@FullName, @Email, @MemberNumber, @MembershipFee)";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@FullName", fan.FullName);
        command.Parameters.AddWithValue("@Email", fan.Email);
        command.Parameters.AddWithValue("@MemberNumber", fan.MemberNumber);
        command.Parameters.AddWithValue("@MembershipFee", fan.MembershipFee);   

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task UpdateFan(int id, Fan fan)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            UPDATE
                Fans
            SET
                FullName = @FullName,
                Email = @Email,
                MemberNumber = @MemberNumber,
                MembershipFee = @MembershipFee
            WHERE
                Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@FullName", fan.FullName);
        command.Parameters.AddWithValue("@Email", fan.Email);
        command.Parameters.AddWithValue("@MemberNumber", fan.MemberNumber);
        command.Parameters.AddWithValue("@MembershipFee", fan.MembershipFee);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteFan(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        var query = "DELETE FROM Fans WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await command.ExecuteNonQueryAsync();
    }
}