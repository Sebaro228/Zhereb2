using BLL.DTOs;
using Zhereb2.Models;
using Zhereb2.Models.Enums;

namespace BLL.Interfaces
{
    public interface IEntryService
    {
        Task<List<MedicalCardEntry>> GetAllEntriesAsync();
        Task<MedicalCardEntry?> GetEntryByIdAsync(string id);
        Task<List<MedicalCardEntry>> GetEntriesByVetAsync(string vetId);
        Task<List<MedicalCardEntry>> GetEntriesByPetAsync(string petId);
        Task<List<MedicalCardEntry>> GetEntriesByStatusAsync(Status status);
        Task<List<MedicalCardEntry>> GetEntriesWithUpcomingRevaccinationAsync(DateOnly untilDate);
        Task<(bool success, string? error, MedicalCardEntry? entry)> CreateEntryAsync(CreateMedicalCardEntryDto entryDto);
        Task<MedicalCardEntry?> UpdateEntryAsync(string id, UpdateMedicalCardEntryDto entryDto);
        Task<bool> DeleteEntryAsync(string id);
        Task<(bool success, string? error)> VaccinateAsync(string id);
        Task<(bool success, string? error)> AppointmentPriceAsync(
            string id,
            double price,
            string? diagnosis,
            string? recommendations);
    }
}
