using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Players;
using EmpalmeHuerva.Repositories.Positions;
using EmpalmeHuerva.Services.DTOs.Players;

namespace EmpalmeHuerva.Services.Players;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _playerRepository;
    private readonly IPositionRepository _positionRepository;
    private readonly IMapper _mapper;

    public PlayerService(
        IPlayerRepository playerRepository,
        IPositionRepository positionRepository,
        IMapper mapper)
    {
        _playerRepository = playerRepository;
        _positionRepository = positionRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PlayerOutDto>> GetAllPlayers(
        string? search = null,
        int? positionId = null,
        bool? isCaptain = null,
        string? orderBy = null,
        bool desc = false)
    {
        if (positionId.HasValue && positionId.Value <= 0)
            throw new ArgumentException("El ID de posición debe ser mayor que cero.");

        var players = await _playerRepository.GetAllPlayers(search, positionId, isCaptain);

        var order = orderBy?.Trim().ToLower();
        if (order == "firstname")
            players = desc ? players.OrderByDescending(p => p.FirstName) : players.OrderBy(p => p.FirstName);
        else if (order == "lastname")
            players = desc ? players.OrderByDescending(p => p.LastName) : players.OrderBy(p => p.LastName);
        else if (order == "jerseynumber")
            players = desc ? players.OrderByDescending(p => p.JerseyNumber) : players.OrderBy(p => p.JerseyNumber);

        return _mapper.Map<IEnumerable<PlayerOutDto>>(players);
    }

    public async Task<IEnumerable<PlayerOutDto>> GetPlayersByPositionId(int positionId)
    {
        if (positionId <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var position = await _positionRepository.GetPositionById(positionId);
        if (position is null) throw new KeyNotFoundException($"No existe una posición con ID: {positionId}.");

        var players = await _playerRepository.GetPlayersByPositionId(positionId);
        return _mapper.Map<IEnumerable<PlayerOutDto>>(players);
    }

    public async Task<PlayerOutDto?> GetPlayerById(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var player = await _playerRepository.GetPlayerById(id);
        return _mapper.Map<PlayerOutDto?>(player);
    }

    public async Task<PlayerOutDto> CreatePlayer(PlayerInDto playerInDto)
    {
        var position = await _positionRepository.GetPositionById(playerInDto.PositionId);
        
        if (position is null) throw new KeyNotFoundException($"No existe una posición con ID: {playerInDto.PositionId}.");

        var player = _mapper.Map<Player>(playerInDto);

        var newId = await _playerRepository.CreatePlayer(player);
        var created = await _playerRepository.GetPlayerById(newId)
            ?? throw new InvalidOperationException("No se pudo recuperar el jugador recién creado.");

        return _mapper.Map<PlayerOutDto>(created);
    }

    public async Task UpdatePlayer(int id, PlayerInDto playerInDto)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _playerRepository.GetPlayerById(id);
        
        if (existing is null) throw new KeyNotFoundException($"No existe un jugador con ID: {id}.");

        var position = await _positionRepository.GetPositionById(playerInDto.PositionId);
        
        if (position is null) throw new KeyNotFoundException($"No existe una posición con ID: {playerInDto.PositionId}.");

        _mapper.Map(playerInDto, existing);

        await _playerRepository.UpdatePlayer(id, existing);
    }

    public async Task DeletePlayer(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _playerRepository.GetPlayerById(id);
        
        if (existing is null) throw new KeyNotFoundException($"No existe un jugador con ID: {id}.");

        await _playerRepository.DeletePlayer(id);
    }
}