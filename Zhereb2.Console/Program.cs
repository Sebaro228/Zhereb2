using Zhereb2.Console.Services;
using Zhereb2.Models;
using Zhereb2.Models.Enums;

var service = new MedicalCardEntryService();

var pet = new Pet
{
    Name = "Rex",
    Species = Species.Dog,
    Breed = "German Shepherd",
    Age = 4,
    VaccinStatus = VaccinStatus.OutDated,
    IsStray = true,
    Emergency = false
};

var vet = new Veterinarian
{
    Name = "Dr. Kovalenko",
    IsOnDuty = true,
    StartDutyTime = new TimeOnly(9, 0),
    EndDutyTime = new TimeOnly(18, 0)
};

var appointmentTime = new DateTime(2026, 11, 28, 14, 0, 0);
var entry = service.CreateEntry(pet, vet, appointmentTime);
service.Vaccinate(entry, pet, appointmentTime.AddMinutes(10));
service.SetAppointmentPrice(entry, pet, 500.0, "Healthy", "Next vaccination in 1 year");
