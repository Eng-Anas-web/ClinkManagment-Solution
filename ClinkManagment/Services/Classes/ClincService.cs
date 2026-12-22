using AutoMapper;
using ClinkManagment.DTOs.Clinc;
using ClinkManagment.Entities;
using ClinkManagment.Repsitory.Interfaces;
using ClinkManagment.Services.Interfaces;

namespace ClinkManagment.Services.Classes
{
    public class ClincService : IClincService
    {
        private readonly IGeneraicRepsitory<Clincs> _clincRepsitory;
        private readonly IMapper _mapper;

        public ClincService(IGeneraicRepsitory<Clincs> clincRepsitory , IMapper mapper)
        {
           _clincRepsitory = clincRepsitory;
            _mapper = mapper;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClincStatusDto updateClincStatusDto, CancellationToken ct = default)
        {
            var clinic = await _clincRepsitory.GetById(id, ct);
            if (clinic is null) return false;
            clinic.IsActive = updateClincStatusDto.IsActive;
            var result = await _clincRepsitory.UpdateAsync(clinic ,ct) > 0;
            return result; 
        }

        public async Task<ClincDto> CreateAsync(CreateClincDto clincDto, CancellationToken ct = default)
        {

            ///Validation [Expetion handling]
            var clinc = _mapper.Map<Clincs>(clincDto);
           await _clincRepsitory.AddAsync(clinc, ct);
            return _mapper.Map<ClincDto>(clinc); 
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clink = await _clincRepsitory.GetById(id, ct);
            if (clink is null) return false;
            var result = await _clincRepsitory.DeleteAsync(clink , ct) > 0;
            return result; 
        }

        public async Task<IEnumerable<ClincDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clincRepsitory.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClincDto>>(clinics); 
        }

        public async Task<ClincDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clincRepsitory.GetById(id, ct);
            return _mapper.Map<ClincDto>(clinic);

        }

        public async Task<bool> UpdateAsync(int id, UpdateClincDto updateClincDto, CancellationToken ct = default)
        {
            var clinic = await _clincRepsitory.GetById(id, ct);
            if (clinic is null) return false;

            _mapper.Map(updateClincDto, clinic);

            var result = await _clincRepsitory.UpdateAsync(clinic, ct) > 0;
            return result; 
            
        }
    }
}
