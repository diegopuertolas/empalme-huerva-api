using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Matches;
using EmpalmeHuerva.Repositories.PlayerMatchStats;
using EmpalmeHuerva.Repositories.Players;
using EmpalmeHuerva.Services.DTOs.PlayerMatchStats;

namespace EmpalmeHuerva.Services.PlayerMatchStats;

public class PlayerMatchStatService : IPlayerMatchStatService
{
    private readonly IPlayerMatchStatRepository _statRepository;
    private readonly IPlayerRepository _playerRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly IMapper _mapper;

    public PlayerMatchStatService(
        IPlayerMatchStatRepository statRepository,
        IPlayerRepository playerRepository,
        IMatchRepository matchRepository,
        IMapper mapper)
    {
        _statRepository = statRepository;
        _playerRepository = playerRepository;
        _matchRepository = matchRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PlayerMatchStatOutDto>> GetAllPlayerMatchStats()
    {
        var stats = await _statRepository.GetAllPlayerMatchStats();
        return _mapper.Map<IEnumerable<PlayerMatchStatOutDto>>(stats);
    }

    public async Task<IEnumerable<PlayerMatchStatOutDto>> GetStatsByPlayerId(int playerId)
    {
        if (playerId <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var player = await _playerRepository.GetPlayerById(playerId);
        if (player is null) throw new KeyNotFoundException($"No existe un jugador con ID: {playerId}.");

        var stats = await _statRepository.GetStatsByPlayerId(playerId);
        return _mapper.Map<IEnumerable<PlayerMatchStatOutDto>>(stats);
    }

    public async Task<IEnumerable<PlayerMatchStatOutDto>> GetStatsByMatchId(int matchId)
    {
        if (matchId <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var match = await _matchRepository.GetMatchById(matchId);
        if (match is null) throw new KeyNotFoundException($"No existe un partido con ID: {matchId}.");

        var stats = await _statRepository.GetStatsByMatchId(matchId);
        return _mapper.Map<IEnumerable<PlayerMatchStatOutDto>>(stats);
    }

    public async Task<PlayerMatchStatOutDto?> GetPlayerMatchStatById(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var stat = await _statRepository.GetPlayerMatchStatById(id);
        
        return _mapper.Map<PlayerMatchStatOutDto?>(stat);
    }

    public async Task<PlayerMatchStatOutDto> CreatePlayerMatchStat(PlayerMatchStatInDto statInDto)
    {
        await ValidateStatData(statInDto);

        var stat = _mapper.Map<PlayerMatchStat>(statInDto);

        var newId = await _statRepository.CreatePlayerMatchStat(stat);
        var created = await _statRepository.GetPlayerMatchStatById(newId)
            ?? throw new InvalidOperationException("No se pudieron recuperar las estadísticas recién creadas.");

        return _mapper.Map<PlayerMatchStatOutDto>(created);
    }

    public async Task UpdatePlayerMatchStat(int id, PlayerMatchStatInDto statInDto)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _statRepository.GetPlayerMatchStatById(id);
        
        if (existing is null) throw new KeyNotFoundException($"No existen estadísticas con ID: {id}.");

        await ValidateStatData(statInDto);

        _mapper.Map(statInDto, existing);

        await _statRepository.UpdatePlayerMatchStat(id, existing);
    }

    public async Task DeletePlayerMatchStat(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _statRepository.GetPlayerMatchStatById(id);
        
        if (existing is null) throw new KeyNotFoundException($"No existen estadísticas con ID: {id}.");

        await _statRepository.DeletePlayerMatchStat(id);
    }

    private async Task ValidateStatData(PlayerMatchStatInDto dto)
    {
        var player = await _playerRepository.GetPlayerById(dto.PlayerId);
        if (player is null) throw new KeyNotFoundException($"No existe un jugador con ID: {dto.PlayerId}.");

        var match = await _matchRepository.GetMatchById(dto.MatchId);
        if (match is null) throw new KeyNotFoundException($"No existe un partido con ID: {dto.MatchId}.");

        if (!match.IsPlayed)
            throw new ArgumentException("No se pueden registrar estadísticas para un partido que aún no se ha jugado.");
    }
}