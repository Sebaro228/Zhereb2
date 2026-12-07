using BLL.DTOs;
using Zhereb2.Models;

namespace BLL.Factories
{
    public abstract class MedicalCardEntryFactory
    {
        public (bool success, string? error, MedicalCardEntry? entry) Create(
            CreateMedicalCardEntryDto entryDto,
            Pet? pet,
            Veterinarian? vet)
        {
            var appointmentTime = TimeOnly.FromDateTime(entryDto.AppointmentTime);
            if (pet == null || vet == null ||
                appointmentTime <= vet.StartDutyTime ||
                appointmentTime >= vet.EndDutyTime)
            {
                return (false, "Incorrect input or veterinarian isn't working", null);
            }

            var scheduleError = ValidateSchedule(entryDto, pet, vet);
            if (scheduleError != null)
            {
                return (false, scheduleError, null);
            }

            var entry = BuildEntry(entryDto, pet, vet);
            return (true, null, entry);
        }

        protected virtual string? ValidateSchedule(
            CreateMedicalCardEntryDto entryDto,
            Pet pet,
            Veterinarian vet) => null;
        protected abstract MedicalCardEntry BuildEntry(
            CreateMedicalCardEntryDto entryDto,
            Pet pet,
            Veterinarian vet);
    }
}
