using AutoMapper;
using ClinkManagment.DTOs.Clinc;
using ClinkManagment.DTOs.Doctor;
using ClinkManagment.Entities;

namespace ClinkManagment.Profiles
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {

            ///Clincs
            CreateMap<Clincs, ClincDto>();
            CreateMap<CreateClincDto, ClincDto>();
            CreateMap<UpdateClincDto, ClincDto>();

            //Doctors
            CreateMap<Doctor, DoctorDto>()
              .ForMember(dest => dest.Title , opt => opt.MapFrom(src => src.Title.ToString()));
            CreateMap<CreateDoctorDto, DoctorDto>(); 
            CreateMap<UpdateDoctorDto , DoctorDto>();
           
        }
    }
}
