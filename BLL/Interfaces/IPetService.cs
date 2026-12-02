using BLL.DTOs;
using Zhereb2.Models;

namespace BLL.Interfaces
{
    public interface IPetService
    {
        Task<List<Pet>> GetAllPetsAsync();
        Task<Pet?> GetPetByIdAsync(string id);
        Task<Pet> CreatePetAsync(CreatePetDto petDto);
        Task<Pet?> UpdatePetAsync(string id, UpdatePetDto petDto);
        Task<bool> DeletePetAsync(string id);
    }
}
