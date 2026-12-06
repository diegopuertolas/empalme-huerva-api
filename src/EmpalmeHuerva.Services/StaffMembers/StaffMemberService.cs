using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Repositories.StaffMembers;
using EmpalmeHuerva.Services.DTOs.StaffMembers;

namespace EmpalmeHuerva.Services.StaffMembers;

public class StaffMemberService : IStaffMemberService
{
    private readonly IStaffMemberRepository _repository;
    private readonly IMapper _mapper;

    public StaffMemberService(IStaffMemberRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<StaffMemberOutDto>> GetAllStaffMembers()
    {
        var staffMembers = await _repository.GetAllStaffMembers();
        return _mapper.Map<IEnumerable<StaffMemberOutDto>>(staffMembers);
    }

    public async Task<StaffMemberOutDto?> GetStaffMemberById(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var staffMember = await _repository.GetStaffMemberById(id);
        return _mapper.Map<StaffMemberOutDto?>(staffMember);
    }

    public async Task<StaffMemberOutDto> CreateStaffMember(StaffMemberInDto staffMemberInDto)
    {
        var staffMember = _mapper.Map<StaffMember>(staffMemberInDto);

        staffMember.Id = await _repository.CreateStaffMember(staffMember);

        return _mapper.Map<StaffMemberOutDto>(staffMember);
    }

    public async Task UpdateStaffMember(int id, StaffMemberInDto staffMemberInDto)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _repository.GetStaffMemberById(id);

        if (existing is null) throw new KeyNotFoundException($"No existe un miembro del staff con ID: {id}.");

        _mapper.Map(staffMemberInDto, existing);

        await _repository.UpdateStaffMember(id, existing);
    }

    public async Task DeleteStaffMember(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

        var existing = await _repository.GetStaffMemberById(id);

        if (existing is null) throw new KeyNotFoundException($"No existe un miembro del Staff con ID: {id}.");

        await _repository.DeleteStaffMember(id);
    }
}