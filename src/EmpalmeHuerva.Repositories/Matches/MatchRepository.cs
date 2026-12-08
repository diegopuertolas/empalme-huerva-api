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

    public async Task<IEnumerable<Match>> GetAllMatches(
        string? search = null,
        bool? isPlayed = null,
        bool? isHomeGame = null,
        int? coachId = null)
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
                s.FullName AS CoachFullName,
                s.Role AS CoachRole,
                s.IsHeadCoach AS CoachIsHeadCoach,
                s.IsActive AS CoachIsActive
            FROM Matches m
            LEFT JOIN StaffMembers s ON m.CoachId = s.Id
            WHERE (@Search IS NULL OR m.Opponent LIKE '%' + @Search + '%' OR m.Competition LIKE '%' + @Search + '%')
              AND (@IsPlayed IS NULL OR m.IsPlayed = @IsPlayed)
              AND (@IsHomeGame IS NULL OR m.IsHomeGame = @IsHomeGame)
              AND (@CoachId IS NULL OR m.CoachId = @CoachId)";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsPlayed", (object?)isPlayed ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsHomeGame", (object?)isHomeGame ?? DBNull.Value);
        command.Parameters.AddWithValue("@CoachId", (object?)coachId ?? DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            matches.Add(MapMatch(reader));
        }

        return matches;
    }

    public async Task<IEnumerable<Match>> GetMatchesByCoachId(int coachId)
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
                s.FullName AS CoachFullName,
                s.Role AS CoachRole,
                s.IsHeadCoach AS CoachIsHeadCoach,
                s.IsActive AS CoachIsActive
            FROM Matches m
            LEFT JOIN StaffMembers s ON m.CoachId = s.Id
            WHERE m.CoachId = @CoachId";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CoachId", coachId);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            matches.Add(MapMatch(reader));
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
                s.FullName AS CoachFullName,
                s.Role AS CoachRole,
                s.IsHeadCoach AS CoachIsHeadCoach,
                s.IsActive AS CoachIsActive
            FROM Matches m
            LEFT JOIN StaffMembers s ON m.CoachId = s.Id
            WHERE m.Id = @Id";

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapMatch(reader);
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

    private static Match MapMatch(SqlDataReader reader)
    {
        var coachIdOrdinal = reader.GetOrdinal("CoachId");
        var coachId = reader.IsDBNull(coachIdOrdinal) ? (int?)null : reader.GetInt32(coachIdOrdinal);

        return new Match
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Opponent = reader.GetString(reader.GetOrdinal("Opponent")),
            Competition = reader.GetString(reader.GetOrdinal("Competition")),
            MatchDate = reader.GetDateTimeOffset(reader.GetOrdinal("MatchDate")),
            GoalsFor = reader.GetInt32(reader.GetOrdinal("GoalsFor")),
            GoalsAgainst = reader.GetInt32(reader.GetOrdinal("GoalsAgainst")),
            IsHomeGame = reader.GetBoolean(reader.GetOrdinal("IsHomeGame")),
            IsPlayed = reader.GetBoolean(reader.GetOrdinal("IsPlayed")),
            CoachId = coachId,
            Coach = coachId is null ? null : new StaffMember
            {
                Id = coachId.Value,
                FullName = reader.GetString(reader.GetOrdinal("CoachFullName")),
                Role = reader.GetString(reader.GetOrdinal("CoachRole")),
                IsHeadCoach = reader.GetBoolean(reader.GetOrdinal("CoachIsHeadCoach")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("CoachIsActive"))
            }
        };
    }
}
