using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Data;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Repositories.StaffMembers;

public class StaffMemberRepository : IStaffMemberRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StaffMemberRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<StaffMember>> GetAllStaffMembers()
    {
        var staffMembers = new List<StaffMember>();

        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                Id,
                FullName,
                Role,
                IsHeadCoach,
                IsActive
            FROM StaffMembers";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            staffMembers.Add(new StaffMember
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Role = reader.GetString(2),
                IsHeadCoach = reader.GetBoolean(3),
                IsActive = reader.GetBoolean(4)
            });
        }

        return staffMembers;
    }

    public async Task<StaffMember?> GetStaffMemberById(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                Id,
                FullName,
                Role,
                IsHeadCoach,
                IsActive
            FROM StaffMembers
            WHERE Id = @Id";
        
        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new StaffMember
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Role = reader.GetString(2),
                IsHeadCoach = reader.GetBoolean(3),
                IsActive = reader.GetBoolean(4)
            };
        }

        return null;
    }

    public async Task<int> CreateStaffMember(StaffMember staffMember)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            INSERT INTO 
                StaffMembers (FullName, Role, IsHeadCoach, IsActive)
            OUTPUT
                INSERTED.Id
            VALUES
                (@FullName, @Role, @IsHeadCoach, @IsActive)
        ";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@FullName", staffMember.FullName);
        command.Parameters.AddWithValue("@Role", staffMember.Role);
        command.Parameters.AddWithValue("@IsHeadCoach", staffMember.IsHeadCoach);
        command.Parameters.AddWithValue("@IsActive", staffMember.IsActive);

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task UpdateStaffMember(int id, StaffMember staffMember)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            UPDATE 
                StaffMembers
            SET
                FullName = @FullName,
                Role = @Role,
                IsHeadCoach = @IsHeadCoach,
                IsActive = @IsActive
            WHERE
                Id = @Id
            ";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@FullName", staffMember.FullName);
        command.Parameters.AddWithValue("@Role", staffMember.Role);
        command.Parameters.AddWithValue("@IsHeadCoach", staffMember.IsHeadCoach);
        command.Parameters.AddWithValue("@IsActive", staffMember.IsActive);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteStaffMember(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = "DELETE FROM StaffMembers WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await command.ExecuteNonQueryAsync();
    }
}