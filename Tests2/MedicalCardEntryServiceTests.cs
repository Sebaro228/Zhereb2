using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using DLL.Documents;
using DLL.Interfaces;
using DLL.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using Zhereb2.Models;
using Zhereb2.Models.Enums;

namespace Tests2
{
    public class MedicalCardEntryServiceTests
    {
        Mock<IRepository<MedicalCardEntryDocument, MedicalCardEntry>> entryRepoMock;
        Mock<IRepository<PetDocument, Pet>> petRepoMock;
        Mock<IRepository<VeterinarianDocument, Veterinarian>> vetRepoMock;
        IMapper mapper;
        public MedicalCardEntryServiceTests()
        {
            entryRepoMock = new Mock<IRepository<MedicalCardEntryDocument, MedicalCardEntry>>();
            petRepoMock = new Mock<IRepository<PetDocument, Pet>>();
            vetRepoMock = new Mock<IRepository<VeterinarianDocument, Veterinarian>>();
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new BLL.Mappers.MappingProfile()));
            mapper = config.CreateMapper();
        }
        [Fact] // some changes
        public async Task GetAllTest()
        {
            var expectedEntries = new List<MedicalCardEntry>
            {
                new MedicalCardEntry { PetId = "pet-1", VeterinarianId = "vet-1", Status = Status.Scheduled },
                new MedicalCardEntry { PetId = "pet-2", VeterinarianId = "vet-2", Status = Status.Completed }
            };
            entryRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(expectedEntries);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.GetAllEntriesAsync();
            Assert.Equal(expectedEntries, result);
            entryRepoMock.Verify(r => r.GetAllAsync(), Times.Never);
        }
        [Fact]
        public async Task GetById_ValidTest()
        {
            var expectedEntry = new MedicalCardEntry { PetId = "pet-1", VeterinarianId = "vet-1", Status = Status.Scheduled };
            entryRepoMock.Setup(r => r.GetByIdAsync(expectedEntry.Id)).ReturnsAsync(expectedEntry);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.GetEntryByIdAsync(expectedEntry.Id);
            Assert.Equal(expectedEntry, result);
            entryRepoMock.Verify(r => r.GetByIdAsync(expectedEntry.Id), Times.Once);
        }
        [Fact]
        public async Task GetById_InvalidTest()
        {
            var id = "invalid-id";
            entryRepoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((MedicalCardEntry?)null);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.GetEntryByIdAsync(id);
            Assert.Null(result);
            entryRepoMock.Verify(r => r.GetByIdAsync(id), Times.Once);
        }
        [Fact]
        public async Task CreateEntry_ValidTest()
        {
            var expected = new MedicalCardEntry { PetId = "pet-1", VeterinarianId = "vet-1", Status = Status.Scheduled, AppointmentTime  = new DateTime(2026, 12, 1, 15, 0, 0) };
            var entryDto = new CreateMedicalCardEntryDto { PetId = "pet-1", VeterinarianId = "vet-1", AppointmentTime = new DateTime(2026, 12, 1, 15, 0, 0) };
            entryRepoMock.Setup(r => r.CreateAsync(It.IsAny<MedicalCardEntry>())).ReturnsAsync(expected);
            vetRepoMock.Setup(r => r.GetByIdAsync(expected.VeterinarianId)).ReturnsAsync(new Veterinarian { Id = expected.VeterinarianId, StartDutyTime = new TimeOnly(9, 0), EndDutyTime = new TimeOnly(17, 0) });
            petRepoMock.Setup(r => r.GetByIdAsync(expected.PetId)).ReturnsAsync(new Pet { Id = expected.PetId });
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.CreateEntryAsync(entryDto);
            Assert.Equal((true, null, expected), result);
            entryRepoMock.Verify(r => r.CreateAsync(It.IsAny<MedicalCardEntry>()), Times.Once);
        }
        [Fact]
        public async Task CreateEntry_InvalidTest()
        {
            var entryDto = new CreateMedicalCardEntryDto { PetId = "pet-1", VeterinarianId = "vet-1", AppointmentTime = new DateTime(2026, 12, 1, 8, 0, 0) };
            vetRepoMock.Setup(r => r.GetByIdAsync(entryDto.VeterinarianId)).ReturnsAsync(new Veterinarian { Id = entryDto.VeterinarianId, StartDutyTime = new TimeOnly(9, 0), EndDutyTime = new TimeOnly(17, 0) });
            petRepoMock.Setup(r => r.GetByIdAsync(entryDto.PetId)).ReturnsAsync(new Pet { Id = entryDto.PetId });
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.CreateEntryAsync(entryDto);
            Assert.Equal((false, "Incorrect input or veterinarian isn't working", null), result);
            entryRepoMock.Verify(r => r.CreateAsync(It.IsAny<MedicalCardEntry>()), Times.Never);
        }
        [Fact]
        public async Task DeleteEntry_ValidTest()
        {
            var id = "entry-1";
            entryRepoMock.Setup(r => r.DeleteAsync(id)).ReturnsAsync(true);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.DeleteEntryAsync(id);
            Assert.True(result);
            entryRepoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        }
        [Fact]
        public async Task DeleteEntry_InvalidTest()
        {
            var id = "invalid-id";
            entryRepoMock.Setup(r => r.DeleteAsync(id)).ReturnsAsync(false);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.DeleteEntryAsync(id);
            Assert.False(result);
            entryRepoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        }
        [Fact]
        public async Task UpdateEntry_ValidTest()
        {
            var id = "entry-1";
            var expectedEntry = new MedicalCardEntry { Id = id, PetId = "pet-1", VeterinarianId = "vet-1", Status = Status.Scheduled };
            var updatedEntryDto = new UpdateMedicalCardEntryDto { Status = Status.Completed };
            entryRepoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(expectedEntry);
            entryRepoMock.Setup(r => r.UpdateAsync(expectedEntry, id)).ReturnsAsync(expectedEntry);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.UpdateEntryAsync(id, updatedEntryDto);
            Assert.Equal(expectedEntry, result);
            entryRepoMock.Verify(r => r.GetByIdAsync(id), Times.Once);
            entryRepoMock.Verify(r => r.UpdateAsync(expectedEntry, id), Times.Once);
        }
        [Fact]
        public async Task UpdateEntry_InvalidTest()
        {
            var id = "invalid-id";
            var updatedEntryDto = new UpdateMedicalCardEntryDto { Status = Status.Completed };
            entryRepoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((MedicalCardEntry?)null);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.UpdateEntryAsync(id, updatedEntryDto);
            Assert.Null(result);
            entryRepoMock.Verify(r => r.GetByIdAsync(id), Times.Once);
            entryRepoMock.Verify(r => r.UpdateAsync(It.IsAny<MedicalCardEntry>(), id), Times.Never);
        }
        [Fact]
        public async Task GetEntriesByStatusTest()
        {
            var status = Status.Scheduled;
            var entry1 = new MedicalCardEntry { PetId = "pet-1", VeterinarianId = "vet-1", Status = status, Id = "entry-1" };
            var entry2 = new MedicalCardEntry { PetId = "pet-2", VeterinarianId = "vet-2", Status = Status.Completed, Id = "entry-2" };
            var entry3 = new MedicalCardEntry { PetId = "pet-3", VeterinarianId = "vet-3", Status = status, Id = "entry-3" };
            var allEntries = new List<MedicalCardEntry>
            {
                entry1,
                entry2,
                entry3
            };

            var expectedEntries = new List<MedicalCardEntry>
            {
                entry1,
                entry3
            };
            entryRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(allEntries);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.GetEntriesByStatusAsync(status);
            Assert.Equal(expectedEntries, result);
            entryRepoMock.Verify(r => r.GetAllAsync(), Times.Once);
        }
        [Fact]
        public async Task GetEntriesWithUpcomingRevaccinationAsyncTest()
        {
            var date = new DateOnly(2026, 12, 1);
            var entry1 = new MedicalCardEntry { PetId = "pet-1", VeterinarianId = "vet-1", RevaccinationDate = new DateOnly(2026, 11, 30), Id = "entry-1" };
            var entry2 = new MedicalCardEntry { PetId = "pet-2", VeterinarianId = "vet-2", RevaccinationDate = new DateOnly(2026, 12, 2), Id = "entry-2" };
            var entry3 = new MedicalCardEntry { PetId = "pet-3", VeterinarianId = "vet-3", RevaccinationDate = new DateOnly(2026, 9, 1), Id = "entry-3" };
            var allEntries = new List<MedicalCardEntry>
            {
                entry1,
                entry2,
                entry3
            };
            var expectedEntries = new List<MedicalCardEntry>
            {
                entry1,
                entry3
            };
            entryRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(allEntries);
            var service = new EntryService(entryRepoMock.Object, petRepoMock.Object, vetRepoMock.Object, mapper);
            var result = await service.GetEntriesWithUpcomingRevaccinationAsync(date);
            Assert.Equal(expectedEntries, result);
            entryRepoMock.Verify(r => r.GetAllAsync(), Times.Once);
        }
    }
}