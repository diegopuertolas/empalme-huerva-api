using EmpalmeHuerva.Services.DTOs.Matches;

namespace EmpalmeHuerva.Services.Matches;

public interface IMatchService
{
    Task<IEnumerable<MatchOutDto>> GetAllMatches(
        string? search = null,
        bool? isPlayed = null,
        bool? isHomeGame = null,
        int? coachId = null,
        string? orderBy = null,
        bool desc = false);
    Task<IEnumerable<MatchOutDto>> GetMatchesByCoachId(int coachId);
    Task<MatchOutDto?> GetMatchById(int id);
    Task<MatchOutDto> CreateMatch(MatchInDto matchInDto);
    Task UpdateMatch(int id, MatchInDto matchInDto);
    Task DeleteMatch(int id);
}
