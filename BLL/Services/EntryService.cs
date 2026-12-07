using AutoMapper;
using BLL.DTOs;
using BLL.Factories;
using BLL.Flyweights;
using BLL.Interfaces;
using BLL.Observers;
using DLL.Documents;
using DLL.Interfaces;
using Zhereb2.Models;
using Zhereb2.Models.Enums;

namespace BLL.Services
{
    public class EntryService : IEntryService
    {
        private readonly IRepository<MedicalCardEntryDocument, MedicalCardEntry> repository;
        private readonly IRepository<PetDocument, Pet> petRepository;
        private readonly IRepository<VeterinarianDocument, Veterinarian> vetRepository;
        private readonly IMapper mapper;
        private readonly IReadOnlyCollection<MedicalCardEntryFactory> factories;
        private readonly IPetBreedFlyweightFactory breedFlyweightFactory;
        private readonly List<IEntryObserver> observers;

        public EntryService(
            IRepository<MedicalCardEntryDocument, MedicalCardEntry> repository,
            IRepository<PetDocument, Pet> petRepository,
            IRepository<VeterinarianDocument, Veterinarian> vetRepository,
            IMapper mapper)
            : this(
                repository,
                petRepository,
                vetRepository,
                mapper,
                [new ScheduledEntryFactory(), new EmergencyEntryFactory(), new VaccinationEntryFactory()],
                new PetBreedFlyweightFactory(),
                [])
        {
        }

        public EntryService(
            IRepository<MedicalCardEntryDocument, MedicalCardEntry> repository,
            IRepository<PetDocument, Pet> petRepository,
            IRepository<VeterinarianDocument, Veterinarian> vetRepository,
            IMapper mapper,
            IEnumerable<MedicalCardEntryFactory> factories)
            : this(
                repository,
                petRepository,
                vetRepository,
                mapper,
                factories,
                new PetBreedFlyweightFactory(),
                [])
        {
        }

        public EntryService(
            IRepository<MedicalCardEntryDocument, MedicalCardEntry> repository,
            IRepository<PetDocument, Pet> petRepository,
            IRepository<VeterinarianDocument, Veterinarian> vetRepository,
            IMapper mapper,
            IEnumerable<MedicalCardEntryFactory> factories,
            IPetBreedFlyweightFactory breedFlyweightFactory)
            : this(
                repository,
                petRepository,
                vetRepository,
                mapper,
                factories,
                breedFlyweightFactory,
                [])
        {
        }

        public EntryService(
            IRepository<MedicalCardEntryDocument, MedicalCardEntry> repository,
            IRepository<PetDocument, Pet> petRepository,
            IRepository<VeterinarianDocument, Veterinarian> vetRepository,
            IMapper mapper,
            IEnumerable<MedicalCardEntryFactory> factories,
            IPetBreedFlyweightFactory breedFlyweightFactory,
            IEnumerable<IEntryObserver> observers)
        {
            this.repository = repository;
            this.petRepository = petRepository;
            this.vetRepository = vetRepository;
            this.mapper = mapper;
            this.factories = factories.ToList();
            this.breedFlyweightFactory = breedFlyweightFactory;
            this.observers = observers.ToList();
        }

        public void Subscribe(IEntryObserver observer)
        {
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        public void Unsubscribe(IEntryObserver observer)
        {
            observers.Remove(observer);
        }

        private async Task NotifyObserversAsync(EntryEvent entryEvent)
        {
            foreach (var observer in observers.ToList())
            {
                await observer.OnEntryChangedAsync(entryEvent);
            }
        }
        public async Task<List<MedicalCardEntry>> GetAllEntriesAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task<MedicalCardEntry?> GetEntryByIdAsync(string id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task<List<MedicalCardEntry>> GetEntriesByVetAsync(string vetId)
        {
            var entries = await repository.GetAllAsync();
            return entries.Where(x => x.VeterinarianId == vetId).ToList();
        }

        public async Task<List<MedicalCardEntry>> GetEntriesByPetAsync(string petId)
        {
            var entries = await repository.GetAllAsync();
            return entries.Where(x => x.PetId == petId).ToList();
        }

        public async Task<List<MedicalCardEntry>> GetEntriesByStatusAsync(Status status)
        {
            var entries = await repository.GetAllAsync();
            return entries.Where(x => x.Status == status).ToList();
        }
        public async Task<List<MedicalCardEntry>> GetEntriesWithUpcomingRevaccinationAsync(DateOnly untilDate)
        {
            var entries = await repository.GetAllAsync();
            return entries.Where(x => x.RevaccinationDate.HasValue && x.RevaccinationDate.Value <= untilDate).ToList();
        }

        public async Task<(bool success, string? error, MedicalCardEntry? entry)> CreateEntryAsync(CreateMedicalCardEntryDto entryDto)
        {
            var vet = await vetRepository.GetByIdAsync(entryDto.VeterinarianId);
            var pet = await petRepository.GetByIdAsync(entryDto.PetId);

            MedicalCardEntryFactory factory = pet?.Emergency == true
                ? factories.OfType<EmergencyEntryFactory>().FirstOrDefault() ?? new EmergencyEntryFactory()
                : entryDto.IsVaccination
                    ? factories.OfType<VaccinationEntryFactory>().FirstOrDefault() ?? new VaccinationEntryFactory()
                    : factories.OfType<ScheduledEntryFactory>().FirstOrDefault() ?? new ScheduledEntryFactory();

            var (success, error, entry) = factory.Create(entryDto, pet, vet);
            if (!success || entry == null)
            {
                return (false, error, null);
            }

            vet!.Appointments.Add(entry);
            await vetRepository.UpdateAsync(vet, vet.Id);
            var created = await repository.CreateAsync(entry);

            var eventType = pet?.Emergency == true
                ? EntryEventType.EmergencyCreated
                : EntryEventType.Created;
            await NotifyObserversAsync(new EntryEvent(eventType, created, pet, vet));

            return (true, null, created);
        }

        public async Task<MedicalCardEntry?> UpdateEntryAsync(string id, UpdateMedicalCardEntryDto entryDto)
        {
            var existing = await repository.GetByIdAsync(id);
            if (existing == null) return null;

            mapper.Map(entryDto, existing);
            return await repository.UpdateAsync(existing, id);
        }

        public async Task<bool> DeleteEntryAsync(string id)
        {
            return await repository.DeleteAsync(id);
        }

        public async Task<(bool success, string? error)> VaccinateAsync(string id)
        {
            var entry = await repository.GetByIdAsync(id);
            if (entry == null || DateTime.Now < entry.AppointmentTime || DateTime.Now > entry.AppointmentTime.AddMinutes(30))
            {
                return (false, "Incorrect id or wrong time for vacciation");
            }

            if (entry.Status == Status.Paid || entry.Status == Status.Completed)
            {
                return (false, "Appointment already completed");
            }

            await Task.Delay(5000);

            var today = DateOnly.FromDateTime(DateTime.Now);
            var pet = await petRepository.GetByIdAsync(entry.PetId);
            if (pet != null)
            {
                pet.VaccinStatus = VaccinStatus.UpToDate;
                await petRepository.UpdateAsync(pet, pet.Id);

                var breedFlyweight = breedFlyweightFactory.GetFlyweight(pet.Species, pet.Breed);
                entry.RevaccinationDate = breedFlyweight.CalculateNextRevaccinationDate(today);
            }
            else
            {
                entry.RevaccinationDate = today.AddYears(1);
            }

            entry.Status = Status.Completed;
            await repository.UpdateAsync(entry, entry.Id);
            await NotifyObserversAsync(new EntryEvent(EntryEventType.Vaccinated, entry, pet));
            return (true, null);
        }

        public async Task<(bool success, string? error)> AppointmentPriceAsync(
            string id,
            double price,
            string? diagnosis,
            string? recommendations)
        {
            var entry = await repository.GetByIdAsync(id);
            if (entry == null)
            {
                return (false, "Incorrect id");
            }

            if (entry.Status != Status.Completed)
            {
                return (false, "Appointment is already paid or still not completed");
            }

            entry.TotalPrice = price;
            var pet = await petRepository.GetByIdAsync(entry.PetId);
            if (pet != null && pet.IsStray)
            {
                entry.TotalPrice *= 0.8;
            }

            entry.Diagnosis = diagnosis;
            entry.DoctorRecommendations = recommendations;
            entry.Status = Status.Paid;
            await repository.UpdateAsync(entry, entry.Id);
            await NotifyObserversAsync(new EntryEvent(EntryEventType.Paid, entry, pet));
            return (true, null);
        }
    }
}
