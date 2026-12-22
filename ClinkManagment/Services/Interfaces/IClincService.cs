using ClinkManagment.DTOs.Clinc;
using ClinkManagment.Entities;

namespace ClinkManagment.Services.Interfaces
{
    public interface IClincService
    {
        Task<IEnumerable<ClincDto>> GetAllAsync(CancellationToken ct = default);
        Task<ClincDto?> GetByIdAsync(int id, CancellationToken ct = default); 
        Task<ClincDto> CreateAsync(CreateClincDto clincDto , CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateClincDto updateClincDto,  CancellationToken ct = default); 
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(int id,UpdateClincStatusDto updateClincStatusDto, CancellationToken ct = default);
        
    }
}
