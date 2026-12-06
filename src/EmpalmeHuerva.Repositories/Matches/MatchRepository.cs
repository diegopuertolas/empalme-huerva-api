using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Data;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Repositories.Matches;

public class MatchRepository : IMatchRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public MatchRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Match>> GetAllMatches()
    {
        var matches = new List<Match>();

        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                m.Id,
                m.Opponent,
                m.Competition,
                m.MatchDate,
                m.GoalsFor,
                m.GoalsAgainst,
                m.IsHomeGame,
                m.IsPlayed,
                m.CoachId,
                s.Id,
                s.FullName,
                s.Role,
                s.IsHeadCoach,
                s.IsActive
            FROM Matches m
            LEFT JOIN StaffMembers s ON m.CoachId = s.Id";

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            matches.Add(new Match
            {
                Id = reader.GetInt32(0),
                Opponent = reader.GetString(1),
                Competition = reader.GetString(2),
                MatchDate = reader.GetDateTimeOffset(3),
                GoalsFor = reader.GetInt32(4),
                GoalsAgainst = reader.GetInt32(5),
                IsHomeGame = reader.GetBoolean(6),
                IsPlayed = reader.GetBoolean(7),
                CoachId = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                Coach = reader.IsDBNull(9) ? null : new StaffMember
                {
                    Id = reader.GetInt32(9),
                    FullName = reader.GetString(10),
                    Role = reader.GetString(11),
                    IsHeadCoach = reader.GetBoolean(12),
                    IsActive = reader.GetBoolean(13)
                }
            });
        }

        return matches;
    }

    public async Task<Match?> GetMatchById(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            SELECT
                m.Id,
                m.Opponent,
                m.Competition,
                m.MatchDate,
                m.GoalsFor,
                m.GoalsAgainst,
                m.IsHomeGame,
                m.IsPlayed,
                m.CoachId,
                s.Id,
                s.FullName,
                s.Role,
                s.IsHeadCoach,
                s.IsActive
            FROM Matches m
            LEFT JOIN StaffMembers s ON m.CoachId = s.Id
            WHERE m.Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Match
            {
                Id = reader.GetInt32(0),
                Opponent = reader.GetString(1),
                Competition = reader.GetString(2),
                MatchDate = reader.GetDateTimeOffset(3),
                GoalsFor = reader.GetInt32(4),
                GoalsAgainst = reader.GetInt32(5),
                IsHomeGame = reader.GetBoolean(6),
                IsPlayed = reader.GetBoolean(7),
                CoachId = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                Coach = reader.IsDBNull(9) ? null : new StaffMember
                {
                    Id = reader.GetInt32(9),
                    FullName = reader.GetString(10),
                    Role = reader.GetString(11),
                    IsHeadCoach = reader.GetBoolean(12),
                    IsActive = reader.GetBoolean(13)
                }
            };
        }

        return null;
    }

    public async Task<int> CreateMatch(Match match)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            INSERT INTO
                Matches (Opponent, Competition, MatchDate, GoalsFor, GoalsAgainst, IsHomeGame, IsPlayed, CoachId)
            OUTPUT
                INSERTED.Id
            VALUES
                (@Opponent, @Competition, @MatchDate, @GoalsFor, @GoalsAgainst, @IsHomeGame, @IsPlayed, @CoachId)";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Opponent", match.Opponent);
        command.Parameters.AddWithValue("@Competition", match.Competition);
        command.Parameters.AddWithValue("@MatchDate", match.MatchDate);
        command.Parameters.AddWithValue("@GoalsFor", match.GoalsFor);
        command.Parameters.AddWithValue("@GoalsAgainst", match.GoalsAgainst);
        command.Parameters.AddWithValue("@IsHomeGame", match.IsHomeGame);
        command.Parameters.AddWithValue("@IsPlayed", match.IsPlayed);
        command.Parameters.AddWithValue("@CoachId", (object?)match.CoachId ?? DBNull.Value);

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task UpdateMatch(int id, Match match)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = @"
            UPDATE
                Matches
            SET
                Opponent = @Opponent,
                Competition = @Competition,
                MatchDate = @MatchDate,
                GoalsFor = @GoalsFor,
                GoalsAgainst = @GoalsAgainst,
                IsHomeGame = @IsHomeGame,
                IsPlayed = @IsPlayed,
                CoachId = @CoachId
            WHERE
                Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Opponent", match.Opponent);
        command.Parameters.AddWithValue("@Competition", match.Competition);
        command.Parameters.AddWithValue("@MatchDate", match.MatchDate);
        command.Parameters.AddWithValue("@GoalsFor", match.GoalsFor);
        command.Parameters.AddWithValue("@GoalsAgainst", match.GoalsAgainst);
        command.Parameters.AddWithValue("@IsHomeGame", match.IsHomeGame);
        command.Parameters.AddWithValue("@IsPlayed", match.IsPlayed);
        command.Parameters.AddWithValue("@CoachId", (object?)match.CoachId ?? DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteMatch(int id)
    {
        await using var connection = await _connectionFactory.CreateOpenConnection();

        string query = "DELETE FROM Matches WHERE Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await command.ExecuteNonQueryAsync();
    }
}