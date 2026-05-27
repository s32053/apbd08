using CodeFirst.DTOs;

namespace CodeFirst.Services;

public interface IDbService
{
    Task<IEnumerable<PCGetDto>> GetAllPCsAsync();
    Task<IEnumerable<ComponentWithQuantityDto>> GetPCComponentsAsync(int pcId);
    Task<PCGetDto> AddPCAsync(PCPostDto dto);
    Task UpdatePCAsync(int id, PCPutDto dto);
    Task RemovePCByIdAsync(int id);
}