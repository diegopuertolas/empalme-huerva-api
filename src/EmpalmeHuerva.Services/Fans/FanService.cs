using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.Fans;
using EmpalmeHuerva.Services.DTOs.Fans;

namespace EmpalmeHuerva.Services.Fans;

public class FanService : IFanService
{
    private readonly IFanRepository _repository;
    private readonly IMapper _mapper;

    public FanService(IFanRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<FanOutDto>> GetAllFans()
    {
        var fans = await _repository.GetAllFans();
        return _mapper.Map<IEnumerable<FanOutDto>>(fans);
    }

    public async Task<FanOutDto?> GetFanById(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que 0");

        var fan = await _repository.GetFanById(id);
        return _mapper.Map<FanOutDto>(fan);
    }

    public async Task<FanOutDto> CreateFan(FanInDto fanInDto)
    {
        var fan = _mapper.Map<Fan>(fanInDto);

        var newId = await _repository.CreateFan(fan);
        var created = await _repository.GetFanById(newId)
            ?? throw new InvalidOperationException("No se pudo recuperar el socio recién creado.");

        return _mapper.Map<FanOutDto>(created);
    }

    public async Task UpdateFan(int id, FanInDto fanInDto)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _repository.GetFanById(id);

        if (existing is null) throw new KeyNotFoundException($"No existe un socio con ID: {id}.");

        _mapper.Map(fanInDto, existing);

        await _repository.UpdateFan(id, existing);
    }

    public async Task DeleteFan(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _repository.GetFanById(id);

        if (existing is null) throw new KeyNotFoundException($"No existe un socio con ID: {id}.");

        await _repository.DeleteFan(id);
    }    
}