using Zhereb2.Console.Services;
using Zhereb2.Models;
using Zhereb2.Models.Enums;

namespace Zhereb2.Tests.Tests
{
    public class MedicalCardEntryServiceTests
    {
        private readonly MedicalCardEntryService _service = new();

        public static IEnumerable<object[]> InvalidDutyTimesData()
        {
            yield return new object[] { new DateTime(2026, 11, 28, 8, 30, 0) };
            yield return new object[] { new DateTime(2026, 11, 28, 9, 0, 0) };
            yield return new object[] { new DateTime(2026, 11, 28, 18, 0, 0) };
            yield return new object[] { new DateTime(2026, 11, 28, 19, 30, 0) };
        }

        [Fact]
        public void CreateEntry_ValidPetAndVet_CreatesScheduledEntryAndAddsToVetAppointments()
        {
            var pet = new Pet { Name = "Rex", Species = Species.Dog, Breed = "Shepherd", Emergency = false };
            var vet = new Veterinarian
            {
                Name = "Dr. Kovalenko",
                StartDutyTime = new TimeOnly(9, 0),
                EndDutyTime = new TimeOnly(18, 0)
            };
            var appointmentTime = new DateTime(2026, 11, 28, 12, 0, 0);

            var entry = _service.CreateEntry(pet, vet, appointmentTime);

            Assert.NotNull(entry);
            Assert.Equal(Status.Scheduled, entry.Status);
            Assert.Equal(pet.Id, entry.PetId);
            Assert.Equal(vet.Id, entry.VeterinarianId);
            Assert.Single(vet.Appointments);
            Assert.Same(entry, vet.Appointments[0]);
        }

        [Fact]
        public void CreateEntry_NullPet_ThrowsArgumentNullException()
        {
            Pet? pet = null;
            var vet = new Veterinarian
            {
                Name = "Dr. Kovalenko",
                StartDutyTime = new TimeOnly(9, 0),
                EndDutyTime = new TimeOnly(18, 0)
            };
            var appointmentTime = new DateTime(2026, 11, 28, 12, 0, 0);

            Assert.Throws<ArgumentNullException>(() =>
                _service.CreateEntry(pet, vet, appointmentTime));
        }

        [Theory]
        [MemberData(nameof(InvalidDutyTimesData))]
        public void CreateEntry_OutsideOrOnBoundaryOfDutyHours_ThrowsArgumentException(DateTime appointmentTime)
        {
            var pet = new Pet { Name = "Rex", Species = Species.Dog, Breed = "Shepherd" };
            var vet = new Veterinarian
            {
                Name = "Dr. Kovalenko",
                StartDutyTime = new TimeOnly(9, 0),
                EndDutyTime = new TimeOnly(18, 0)
            };

            Assert.Throws<ArgumentException>(() =>
                _service.CreateEntry(pet, vet, appointmentTime));
        }

        [Fact]
        public void CreateEntry_NonEmergencyWhenVetIsBusy_ThrowsInvalidOperationException()
        {
            var pet = new Pet { Name = "Luna", Species = Species.Cat, Breed = "Siamese", Emergency = false };
            var existingTime = new DateTime(2026, 11, 28, 14, 0, 0);
            var vet = new Veterinarian
            {
                Name = "Dr. Kovalenko",
                StartDutyTime = new TimeOnly(9, 0),
                EndDutyTime = new TimeOnly(18, 0),
                Appointments = new List<MedicalCardEntry>
                {
                    new MedicalCardEntry { AppointmentTime = existingTime }
                }
            };

            Assert.Throws<InvalidOperationException>(() =>
                _service.CreateEntry(pet, vet, existingTime.AddMinutes(15)));
        }

        [Fact]
        public void CreateEntry_EmergencyWhenVetIsBusy_AllowsBooking()
        {
            var pet = new Pet { Name = "Luna", Species = Species.Cat, Breed = "Siamese", Emergency = true };
            var existingTime = new DateTime(2026, 11, 28, 14, 0, 0);
            var vet = new Veterinarian
            {
                Name = "Dr. Kovalenko",
                StartDutyTime = new TimeOnly(9, 0),
                EndDutyTime = new TimeOnly(18, 0),
                Appointments = new List<MedicalCardEntry>
                {
                    new MedicalCardEntry { AppointmentTime = existingTime }
                }
            };

            var entry = _service.CreateEntry(pet, vet, existingTime.AddMinutes(15));

            Assert.NotNull(entry);
            Assert.Equal(2, vet.Appointments.Count);
        }

        [Fact]
        public void Vaccinate_ValidTimeAndScheduledStatus_UpdatesPetAndEntry()
        {
            var pet = new Pet { Name = "Rex", Species = Species.Dog, Breed = "Shepherd", VaccinStatus = VaccinStatus.OutDated };
            var appointmentTime = new DateTime(2026, 11, 28, 10, 0, 0);
            var entry = new MedicalCardEntry
            {
                PetId = pet.Id,
                AppointmentTime = appointmentTime,
                Status = Status.Scheduled
            };
            var currentTime = appointmentTime.AddMinutes(10);

            var result = _service.Vaccinate(entry, pet, currentTime);

            Assert.Same(entry, result);
            Assert.Equal(Status.Completed, entry.Status);
            Assert.Equal(VaccinStatus.UpToDate, pet.VaccinStatus);
            Assert.True(entry.RevaccinationDate.HasValue);
            Assert.Equal(DateOnly.FromDateTime(currentTime).AddYears(1), entry.RevaccinationDate);
            Assert.False(entry.Status == Status.Scheduled);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(31)]
        [InlineData(60)]
        public void Vaccinate_OutsideAppointmentWindow_ThrowsArgumentOutOfRangeException(int minutesOffset)
        {
            var pet = new Pet { Name = "Rex", Species = Species.Dog, Breed = "Shepherd" };
            var appointmentTime = new DateTime(2026, 11, 28, 10, 0, 0);
            var entry = new MedicalCardEntry
            {
                PetId = pet.Id,
                AppointmentTime = appointmentTime,
                Status = Status.Scheduled
            };

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _service.Vaccinate(entry, pet, appointmentTime.AddMinutes(minutesOffset)));
        }

        [Theory]
        [InlineData(Status.Completed)]
        [InlineData(Status.Paid)]
        public void Vaccinate_AlreadyCompletedOrPaid_ThrowsInvalidOperationException(Status status)
        {
            var pet = new Pet { Name = "Rex", Species = Species.Dog, Breed = "Shepherd" };
            var appointmentTime = new DateTime(2026, 11, 28, 10, 0, 0);
            var entry = new MedicalCardEntry
            {
                PetId = pet.Id,
                AppointmentTime = appointmentTime,
                Status = status
            };

            Assert.Throws<InvalidOperationException>(() =>
                _service.Vaccinate(entry, pet, appointmentTime.AddMinutes(5)));
        }

        [Theory]
        [ClassData(typeof(AppointmentPriceTestData))]
        public void SetAppointmentPrice_CompletedEntry_AppliesStrayDiscountWhenApplicable(
            double basePrice,
            bool isStray,
            double expectedPrice)
        {
            var pet = new Pet { Name = "Milo", Species = Species.Cat, Breed = "Mixed", IsStray = isStray };
            var entry = new MedicalCardEntry { PetId = pet.Id, Status = Status.Completed };

            var finalPrice = _service.SetAppointmentPrice(entry, pet, basePrice, "Healthy", "None");

            Assert.Equal(expectedPrice, finalPrice);
            Assert.Equal(Status.Paid, entry.Status);
        }

        [Fact]
        public void SetAppointmentPrice_StrayPet_PriceIsLowerAndWithinDiscountedRange()
        {
            var pet = new Pet { Name = "Milo", Species = Species.Cat, Breed = "Mixed", IsStray = true };
            var entry = new MedicalCardEntry { PetId = pet.Id, Status = Status.Completed };

            var finalPrice = _service.SetAppointmentPrice(entry, pet, 500.0, "Checkup", "Rest");

            Assert.NotEqual(500.0, finalPrice);
            Assert.InRange(finalPrice, 350.0, 450.0);
            Assert.NotInRange(finalPrice, 451.0, 1000.0);
        }

        [Fact]
        public void SetAppointmentPrice_NegativePrice_ThrowsArgumentOutOfRangeException()
        {
            var pet = new Pet { Name = "Milo", Species = Species.Cat, Breed = "Mixed" };
            var entry = new MedicalCardEntry { PetId = pet.Id, Status = Status.Completed };

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _service.SetAppointmentPrice(entry, pet, -10.0, "Checkup", "Rest"));
        }

        [Fact]
        public void SetAppointmentPrice_NotCompletedEntry_ThrowsInvalidOperationException()
        {
            var pet = new Pet { Name = "Milo", Species = Species.Cat, Breed = "Mixed" };
            var entry = new MedicalCardEntry { PetId = pet.Id, Status = Status.Scheduled };

            Assert.Throws<InvalidOperationException>(() =>
                _service.SetAppointmentPrice(entry, pet, 300.0, "Checkup", "Rest"));
        }

        [Fact]
        public void GetEntryById_ExistingAndMissingEntries_ReturnsSameOrNull()
        {
            var firstEntry = new MedicalCardEntry { PetId = "p1", VeterinarianId = "v1" };
            var secondEntry = new MedicalCardEntry { PetId = "p2", VeterinarianId = "v1" };
            var entries = new List<MedicalCardEntry> { firstEntry, secondEntry };

            var found = _service.GetEntryById(entries, firstEntry.Id);
            var missing = _service.GetEntryById(entries, "non-existent-id");

            Assert.NotNull(found);
            Assert.Same(firstEntry, found);
            Assert.NotSame(secondEntry, found);
            Assert.Null(missing);
        }

        [Fact]
        public void FormatEntrySummary_PaidEntry_MatchesExpectedPattern()
        {
            var pet = new Pet { Name = "Rex", Species = Species.Dog, Breed = "Shepherd" };
            var entry = new MedicalCardEntry
            {
                PetId = pet.Id,
                Status = Status.Paid,
                Diagnosis = "Healthy",
                TotalPrice = 400.0
            };

            var summary = _service.FormatEntrySummary(entry, pet);

            Assert.StartsWith("Entry ", summary);
            Assert.Contains("Pet: Rex", summary);
            Assert.Contains("Diagnosis: Healthy", summary);
            Assert.Matches(@"^Entry [a-fA-F0-9]+ \| Pet: .+ \| Status: Paid \| Diagnosis: .+ \| Total: \d+\.\d{2}$", summary);
        }
    }
}
