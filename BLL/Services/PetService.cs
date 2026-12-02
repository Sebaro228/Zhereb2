using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using DLL.Documents;
using DLL.Interfaces;
using DLL.Repositories;
using Zhereb2.Models;

namespace BLL.Services
{
    public class PetService(IRepository<PetDocument, Pet> repository, IEntryService entryService, IMapper mapper) : IPetService
    {
        public async Task<List<Pet>> GetAllPetsAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task<Pet?> GetPetByIdAsync(string id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task<Pet> CreatePetAsync(CreatePetDto petDto)
        {
            var pet = mapper.Map<Pet>(petDto);
            return await repository.CreateAsync(pet);
        }

        public async Task<Pet?> UpdatePetAsync(string id, UpdatePetDto petDto)
        {
            var existing = await repository.GetByIdAsync(id);
            if (existing == null) return null;
            mapper.Map(petDto, existing);
            return await repository.UpdateAsync(existing, id);
        }

        public async Task<bool> DeletePetAsync(string id)
        {
            var entries = await entryService.GetAllEntriesAsync();
            var entriesToDelete = entries.Where(e => e.PetId == id).ToList();
            foreach (var entry in entriesToDelete) await entryService.DeleteEntryAsync(entry.Id);
            return await repository.DeleteAsync(id);
        }
    }
}
