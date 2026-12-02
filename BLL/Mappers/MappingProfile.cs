using AutoMapper;
using BLL.DTOs;
using Zhereb2.Models;

namespace BLL.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreatePetDto, Pet>();
            CreateMap<UpdatePetDto, Pet>();

            CreateMap<CreateVeterinarianDto, Veterinarian>();
            CreateMap<UpdateVeterinarianDto, Veterinarian>();

            CreateMap<CreateMedicalCardEntryDto, MedicalCardEntry>();
            CreateMap<UpdateMedicalCardEntryDto, MedicalCardEntry>();

            CreateMap<RegisterRequest, User>();
        }
    }
}
