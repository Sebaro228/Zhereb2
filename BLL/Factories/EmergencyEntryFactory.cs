using BLL.DTOs;
using Zhereb2.Models;
using Zhereb2.Models.Enums;

namespace BLL.Factories
{
    public class EmergencyEntryFactory : MedicalCardEntryFactory
    {
        protected override MedicalCardEntry BuildEntry(
            CreateMedicalCardEntryDto entryDto,
            Pet pet,
            Veterinarian vet)
        {
            return new MedicalCardEntry
            {
                AppointmentTime = entryDto.AppointmentTime,
                PetId = pet.Id,
                VeterinarianId = vet.Id,
                Status = Status.InProgress,
                Diagnosis = "Emergency intake"
            };
        }
    }
}
