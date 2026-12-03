using AutoMapper;
using BLL.DTOs;
using Zhereb2.Models;

namespace BLL.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreatePetDto, Pet>().ReverseMap();
            CreateMap<UpdatePetDto, Pet>().ReverseMap();

            CreateMap<CreateVeterinarianDto, Veterinarian>().ReverseMap();
            CreateMap<UpdateVeterinarianDto, Veterinarian>().ReverseMap();

            CreateMap<CreateMedicalCardEntryDto, MedicalCardEntry>().ReverseMap();
            CreateMap<UpdateMedicalCardEntryDto, MedicalCardEntry>().ReverseMap ();

            CreateMap<RegisterRequest, User>().ReverseMap();
        }
    }
}
