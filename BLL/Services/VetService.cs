using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using DLL.Documents;
using DLL.Interfaces;
using DLL.Repositories;
using Zhereb2.Models;

namespace BLL.Services
{
    public class VetService(IRepository<VeterinarianDocument, Veterinarian> repository, IEntryService entryService, IMapper mapper) : IVetService
    {
        public async Task<List<Veterinarian>> GetAllVetsAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task<Veterinarian?> GetVetByIdAsync(string id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task<Veterinarian> CreateVetAsync(CreateVeterinarianDto vetDto)
        {
            var vet = mapper.Map<Veterinarian>(vetDto);
            return await repository.CreateAsync(vet);
        }

        public async Task<Veterinarian?> UpdateVetAsync(string id, UpdateVeterinarianDto vetDto)
        {
            var existing = await repository.GetByIdAsync(id);
            if (existing == null) return null;

            mapper.Map(vetDto, existing);
            return await repository.UpdateAsync(existing, id);
        }

        public async Task<bool> DeleteVetAsync(string id)
        {
            var entries = await entryService.GetAllEntriesAsync();
            var entriesToDelete = entries.Where(e => e.VeterinarianId == id).ToList();
            foreach (var entry in entriesToDelete) await entryService.DeleteEntryAsync(entry.Id);
            return await repository.DeleteAsync(id);
        }
    }
}
