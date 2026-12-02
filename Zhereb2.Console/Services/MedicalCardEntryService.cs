using System.Globalization;
using Zhereb2.Models;
using Zhereb2.Models.Enums;

namespace Zhereb2.Console.Services
{
    public class MedicalCardEntryService
    {
        public MedicalCardEntry CreateEntry(Pet? pet, Veterinarian? vet, DateTime appointmentTime)
        {
            if (pet == null || vet == null)
            {
                throw new ArgumentNullException(pet == null ? nameof(pet) : nameof(vet), "Pet and veterinarian are required.");
            }

            var time = TimeOnly.FromDateTime(appointmentTime);
            if (time <= vet.StartDutyTime || time >= vet.EndDutyTime)
            {
                throw new ArgumentException("Incorrect input or veterinarian isn't working.");
            }

            if (!pet.Emergency && vet.Appointments.Any(a =>
                    appointmentTime >= a.AppointmentTime &&
                    appointmentTime <= a.AppointmentTime.AddMinutes(30)))
            {
                throw new InvalidOperationException("The veterinarian is busy at the moment.");
            }

            var entry = new MedicalCardEntry
            {
                AppointmentTime = appointmentTime,
                PetId = pet.Id,
                VeterinarianId = vet.Id,
                Status = Status.Scheduled
            };

            vet.Appointments.Add(entry);
            return entry;
        }

        public MedicalCardEntry Vaccinate(MedicalCardEntry? entry, Pet? pet, DateTime currentTime)
        {
            ArgumentNullException.ThrowIfNull(entry);

            if (currentTime < entry.AppointmentTime || currentTime > entry.AppointmentTime.AddMinutes(30))
            {
                throw new ArgumentOutOfRangeException(nameof(currentTime), "Incorrect id or wrong time for vaccination.");
            }

            if (entry.Status == Status.Paid || entry.Status == Status.Completed)
            {
                throw new InvalidOperationException("Appointment already completed.");
            }

            if (pet != null)
            {
                pet.VaccinStatus = VaccinStatus.UpToDate;
            }

            entry.RevaccinationDate = DateOnly.FromDateTime(currentTime).AddYears(1);
            entry.Status = Status.Completed;
            return entry;
        }

        public double SetAppointmentPrice(
            MedicalCardEntry? entry,
            Pet? pet,
            double price,
            string? diagnosis,
            string? recommendations)
        {
            ArgumentNullException.ThrowIfNull(entry);

            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
            }

            if (entry.Status != Status.Completed)
            {
                throw new InvalidOperationException("Appointment is already paid or still not completed.");
            }

            entry.TotalPrice = price;
            if (pet != null && pet.IsStray)
            {
                entry.TotalPrice *= 0.8;
            }

            entry.Diagnosis = diagnosis;
            entry.DoctorRecommendations = recommendations;
            entry.Status = Status.Paid;
            return entry.TotalPrice;
        }

        public MedicalCardEntry? GetEntryById(IEnumerable<MedicalCardEntry> entries, string id)
        {
            ArgumentNullException.ThrowIfNull(entries);

            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Entry id cannot be empty.", nameof(id));
            }

            return entries.FirstOrDefault(x => x.Id == id);
        }

        public List<MedicalCardEntry> GetEntriesByVet(IEnumerable<MedicalCardEntry> entries, string vetId)
        {
            ArgumentNullException.ThrowIfNull(entries);

            if (string.IsNullOrWhiteSpace(vetId))
            {
                throw new ArgumentException("Veterinarian id cannot be empty.", nameof(vetId));
            }

            return entries.Where(x => x.VeterinarianId == vetId).ToList();
        }

        public string FormatEntrySummary(MedicalCardEntry entry, Pet pet)
        {
            ArgumentNullException.ThrowIfNull(entry);
            ArgumentNullException.ThrowIfNull(pet);

            var diagnosis = string.IsNullOrWhiteSpace(entry.Diagnosis) ? "None" : entry.Diagnosis;
            return $"Entry {entry.Id} | Pet: {pet.Name} | Status: {entry.Status} | Diagnosis: {diagnosis} | Total: {entry.TotalPrice.ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
