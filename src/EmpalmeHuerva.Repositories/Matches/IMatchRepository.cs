using EmpalmeHuerva.Domain.Entities;

namespace EmpalmeHuerva.Repositories.Matches;

public interface IMatchRepository
{
    Task<IEnumerable<Match>> GetAllMatches(
        string? search = null,
        bool? isPlayed = null,
        bool? isHomeGame = null,
        int? coachId = null);
    Task<IEnumerable<Match>> GetMatchesByCoachId(int coachId);
    Task<Match?> GetMatchById(int id);
    Task<int> CreateMatch(Match match);
    Task UpdateMatch(int id, Match match);
    Task DeleteMatch(int id);
}