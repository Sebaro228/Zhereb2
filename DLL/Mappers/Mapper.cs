using DLL.Documents;
using Zhereb2.Models;

namespace DLL.Mappers
{
    public static class Mapper 
    {
        public static PetDocument ToDocument(Pet pet) => new PetDocument
        {
            Id = pet.Id,
            Name = pet.Name,
            MicrochipNumber = pet.MicrochipNumber,
            Species = pet.Species,
            VaccinStatus = pet.VaccinStatus,
            Breed = pet.Breed,
            IsStray = pet.IsStray,
            Age = pet.Age,
            Emergency = pet.Emergency
        };

        public static Pet ToDomain(PetDocument document) => new Pet
        {
            Id = document.Id,
            Name = document.Name,
            MicrochipNumber = document.MicrochipNumber,
            Species = document.Species,
            VaccinStatus = document.VaccinStatus,
            Breed = document.Breed,
            IsStray = document.IsStray,
            Age = document.Age,
            Emergency = document.Emergency
        };  

        public static VeterinarianDocument ToDocument(Veterinarian vet) => new VeterinarianDocument
        {
            Id = vet.Id,
            Name = vet.Name,
            IsOnDuty = vet.IsOnDuty,
            Appointments = vet.Appointments?.Select(a => ToDocument(a)).ToList() ?? new List<MedicalCardEntryDocument>(),
            StartDutyTime = vet.StartDutyTime,
            EndDutyTime = vet.EndDutyTime
        };

        public static Veterinarian ToDomain(VeterinarianDocument document) => new Veterinarian
        {
            Id = document.Id,
            Name = document.Name, 
            IsOnDuty = document.IsOnDuty,
            Appointments = document.Appointments?.Select(a => ToDomain(a)).ToList() ?? new List<MedicalCardEntry>(),
            StartDutyTime = document.StartDutyTime,
            EndDutyTime = document.EndDutyTime
        };

        public static MedicalCardEntryDocument ToDocument(MedicalCardEntry entry) => new MedicalCardEntryDocument
        {
            Id = entry.Id,
            AppointmentTime = entry.AppointmentTime,
            RevaccinationDate = entry.RevaccinationDate,
            Status = entry.Status,
            PetId = entry.PetId,
            VeterinarianId = entry.VeterinarianId,
            TotalPrice = entry.TotalPrice,
            Diagnosis = entry.Diagnosis,
            DoctorRecommendations = entry.DoctorRecommendations
        };

        public static MedicalCardEntry ToDomain(MedicalCardEntryDocument document) => new MedicalCardEntry
        {
            Id = document.Id,
            AppointmentTime = document.AppointmentTime,
            RevaccinationDate = document.RevaccinationDate,
            Status = document.Status,
            PetId = document.PetId,
            VeterinarianId = document.VeterinarianId,
            TotalPrice = document.TotalPrice,
            Diagnosis = document.Diagnosis,
            DoctorRecommendations = document.DoctorRecommendations
        };

        public static RefreshTokenDocument ToDocument(RefreshToken refreshToken) => new RefreshTokenDocument
        {
            Id = refreshToken.Id,
            Token = refreshToken.Token,
            Expired = refreshToken.Expired,
            Created = refreshToken.Created,
            IsRevoked = refreshToken.isRevoked,
            UserId = refreshToken.UserId
        };

        public static RefreshToken ToDomain(RefreshTokenDocument document) => new RefreshToken
        {
            Id = document.Id,
            Token = document.Token,
            Expired = document.Expired,
            Created = document.Created,
            isRevoked = document.IsRevoked,
            UserId = document.UserId
        };
    }
}
