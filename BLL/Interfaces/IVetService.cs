using BLL.DTOs;
using Zhereb2.Models;

namespace BLL.Interfaces
{
    public interface IVetService
    {
        Task<List<Veterinarian>> GetAllVetsAsync();
        Task<Veterinarian?> GetVetByIdAsync(string id);
        Task<Veterinarian> CreateVetAsync(CreateVeterinarianDto vetDto);
        Task<Veterinarian?> UpdateVetAsync(string id, UpdateVeterinarianDto vetDto);
        Task<bool> DeleteVetAsync(string id);
    }
}
