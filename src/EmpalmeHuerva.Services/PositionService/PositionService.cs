using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.PositionRepository;
using EmpalmeHuerva.Services.DTOs.Positions;

namespace EmpalmeHuerva.Services.PositionService;

public class PositionService : IPositionService
{
    private readonly IPositionRepository _repository;

    public PositionService(IPositionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Position>> GetAllPositions()
    {
        return await _repository.GetAllPositions();
    }

    public async Task<Position?> GetPositionById(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero");

        return await _repository.GetPositionById(id);
    }
    
    public async Task<Position> CreatePosition(PositionDto positionDto)
    {
        var position = new Position
        {
            Name = positionDto.Name.Trim(),
            Abbreviation = positionDto.Abbreviation.Trim().ToUpper()
        };

        position.Id = await _repository.CreatePosition(position);
        return position;        
    }

    public async Task UpdatePosition(int id, PositionDto positionDto)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _repository.GetPositionById(id);

        if (existing is null) throw new KeyNotFoundException($"No existe una posición con ID: {id}.");

        var position = new Position
        {
            Id = id,
            Name = positionDto.Name.Trim(),
            Abbreviation = positionDto.Abbreviation.Trim().ToUpper()
        };

        await _repository.UpdatePosition(id, position);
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