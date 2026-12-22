using ClinkManagment.DTOs.Doctor;
using ClinkManagment.Entities;

namespace ClinkManagment.Services.Interfaces
{
    public interface IDocotorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default); 
        Task<DoctorDto> CreateAsync( CreateDoctorDto doctorDto , CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateDoctorDto doctorDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
