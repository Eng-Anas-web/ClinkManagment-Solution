using AutoMapper;
using ClinkManagment.DTOs.Doctor;
using ClinkManagment.Entities;
using ClinkManagment.Repsitory.Interfaces;
using ClinkManagment.Services.Interfaces;

namespace ClinkManagment.Services.Classes
{
    public class DoctorService : IDocotorService
    {
        private readonly IGeneraicRepsitory<Doctor> _doctorRepsitory;
        private readonly IMapper _mapper;

        public DoctorService(IGeneraicRepsitory<Doctor> doctorRepsitory , IMapper mapper)
        {
            _doctorRepsitory = doctorRepsitory;
            _mapper = mapper;
        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto doctorDto, CancellationToken ct = default)
        {
           var doctor =  _mapper.Map<Doctor>(doctorDto);
            await _doctorRepsitory.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepsitory.GetById(id, ct);
            if (doctor is null) return false;
            var result = await _doctorRepsitory.DeleteAsync(doctor ,  ct) > 0;
            return result; 
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctor = await _doctorRepsitory.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctor);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepsitory.GetById(id, ct);
            return _mapper.Map<DoctorDto>(doctor); 
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto doctorDto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepsitory.GetById(id, ct);
            if (doctor is null) return false;
            _mapper.Map(doctorDto , doctor);
            var result = await _doctorRepsitory.UpdateAsync(doctor, ct) > 0;
            return result; 
        }
    }
}
