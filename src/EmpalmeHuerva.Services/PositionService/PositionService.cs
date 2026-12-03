using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.PositionRepository;
using EmpalmeHuerva.Services.DTOs.Positions;

namespace EmpalmeHuerva.Services.PositionService;

public class PositionService : IPositionService
{
    private readonly IPositionRepository _repository;
    private readonly IMapper _mapper;

    public PositionService(IPositionRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PositionOutDto>> GetAllPositions()
    {
        var positions = await _repository.GetAllPositions();
        return _mapper.Map<IEnumerable<PositionOutDto>>(positions);
    }

    public async Task<PositionOutDto?> GetPositionById(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero");

        var position = await _repository.GetPositionById(id);
        return _mapper.Map<PositionOutDto?>(position);
    }
    
    public async Task<PositionOutDto> CreatePosition(PositionInDto positionInDto)
    {
        var position = _mapper.Map<Position>(positionInDto);

        position.Id = await _repository.CreatePosition(position);
        
        return _mapper.Map<PositionOutDto>(position);        
    }

    public async Task UpdatePosition(int id, PositionInDto positionInDto)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _repository.GetPositionById(id);

        if (existing is null) throw new KeyNotFoundException($"No existe una posición con ID: {id}.");

        _mapper.Map(positionInDto, existing);

        await _repository.UpdatePosition(id, existing);
    }

    public async Task DeletePosition(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero");

        var existing = await _repository.GetPositionById(id);

        if (existing is null) throw new KeyNotFoundException($"No existe una posición con ID: {id}.");

        if (await _repository.HasPlayers(id)) throw new InvalidOperationException("No se puede eliminar la posición porque tiene jugadores asignados");

        await _repository.DeletePosition(id); 
    }
}