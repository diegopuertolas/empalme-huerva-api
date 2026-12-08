using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Matches;
using EmpalmeHuerva.Repositories.StaffMembers;
using EmpalmeHuerva.Services.DTOs.Matches;

namespace EmpalmeHuerva.Services.Matches;

public class MatchService : IMatchService
{
    private readonly IMatchRepository _matchRepository;
    private readonly IStaffMemberRepository _staffMemberRepository;
    private readonly IMapper _mapper;

    public MatchService(
        IMatchRepository matchRepository,
        IStaffMemberRepository staffMemberRepository,
        IMapper mapper)
    {
        _matchRepository = matchRepository;
        _staffMemberRepository = staffMemberRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MatchOutDto>> GetAllMatches(
        string? search = null,
        bool? isPlayed = null,
        bool? isHomeGame = null,
        int? coachId = null,
        string? orderBy = null,
        bool desc = false)
    {
        if (coachId.HasValue && coachId.Value <= 0)
            throw new ArgumentException("El ID de entrenador debe ser mayor que cero.");

        var matches = await _matchRepository.GetAllMatches(search, isPlayed, isHomeGame, coachId);

        var order = orderBy?.Trim().ToLower();
        if (order == "matchdate")
            matches = desc ? matches.OrderByDescending(m => m.MatchDate) : matches.OrderBy(m => m.MatchDate);
        else if (order == "opponent")
            matches = desc ? matches.OrderByDescending(m => m.Opponent) : matches.OrderBy(m => m.Opponent);
        else if (order == "goalsfor")
            matches = desc ? matches.OrderByDescending(m => m.GoalsFor) : matches.OrderBy(m => m.GoalsFor);

        return _mapper.Map<IEnumerable<MatchOutDto>>(matches);
    }

    public async Task<IEnumerable<MatchOutDto>> GetMatchesByCoachId(int coachId)
    {
        if (coachId <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var coach = await _staffMemberRepository.GetStaffMemberById(coachId);
        if (coach is null) throw new KeyNotFoundException($"No existe un miembro del staff con ID: {coachId}.");

        var matches = await _matchRepository.GetMatchesByCoachId(coachId);
        return _mapper.Map<IEnumerable<MatchOutDto>>(matches);
    }

    public async Task<MatchOutDto?> GetMatchById(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var match = await _matchRepository.GetMatchById(id);
        
        return _mapper.Map<MatchOutDto?>(match);
    }

    public async Task<MatchOutDto> CreateMatch(MatchInDto matchInDto)
    {
        await ValidateMatchData(matchInDto);

        var match = _mapper.Map<Match>(matchInDto);

        var newId = await _matchRepository.CreateMatch(match);
        var created = await _matchRepository.GetMatchById(newId)
            ?? throw new InvalidOperationException("No se pudo recuperar el partido recién creado.");

        return _mapper.Map<MatchOutDto>(created);
    }

    public async Task UpdateMatch(int id, MatchInDto matchInDto)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _matchRepository.GetMatchById(id);
        
        if (existing is null) throw new KeyNotFoundException($"No existe un partido con ID: {id}.");

        await ValidateMatchData(matchInDto);

        _mapper.Map(matchInDto, existing);

        await _matchRepository.UpdateMatch(id, existing);
    }

    public async Task DeleteMatch(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _matchRepository.GetMatchById(id);
        
        if (existing is null) throw new KeyNotFoundException($"No existe un partido con ID: {id}.");

        await _matchRepository.DeleteMatch(id);
    }

    private async Task ValidateMatchData(MatchInDto dto)
    {
        if (!dto.IsPlayed && (dto.GoalsFor > 0 || dto.GoalsAgainst > 0))
            throw new ArgumentException("Un partido no jugado debe tener marcador 0-0.");

        var coach = await _staffMemberRepository.GetStaffMemberById(dto.CoachId);

        if (coach is null) throw new KeyNotFoundException($"No existe un miembro del staff con ID: {dto.CoachId}.");
    }
}
