using BLL.DTOs;
using Zhereb2.Models;
using Zhereb2.Models.Enums;

namespace BLL.Factories
{
    public class VaccinationEntryFactory : MedicalCardEntryFactory
    {
        protected override string? ValidateSchedule(
            CreateMedicalCardEntryDto entryDto,
            Pet pet,
            Veterinarian vet)
        {
            if (pet.Emergency)
            {
                return null;
            }

            var isBusy = vet.Appointments.Any(a =>
                entryDto.AppointmentTime >= a.AppointmentTime &&
                entryDto.AppointmentTime <= a.AppointmentTime.AddMinutes(30));

            return isBusy ? "The veterinarian is busy at the moment" : null;
        }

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
                Status = Status.Scheduled,
                DoctorRecommendations = "Scheduled vaccination"
            };
        }
    }
}
