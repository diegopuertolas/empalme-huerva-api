using EmpalmeHuerva.Services.DTOs.Matches;

namespace EmpalmeHuerva.Services.Matches;

public interface IMatchService
{
    Task<IEnumerable<MatchOutDto>> GetAllMatches();
    Task<IEnumerable<MatchOutDto>> GetMatchesByCoachId(int coachId);
    Task<MatchOutDto?> GetMatchById(int id);
    Task<MatchOutDto> CreateMatch(MatchInDto matchInDto);
    Task UpdateMatch(int id, MatchInDto matchInDto);
    Task DeleteMatch(int id);
}
