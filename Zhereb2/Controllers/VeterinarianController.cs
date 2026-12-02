using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Zhereb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VeterinarianController(IVetService vetService) : ControllerBase
    {
        [HttpGet("GetVet/{id}")]
        public async Task<IActionResult> GetVeterinarian(string id)
        {
            var veterinarian = await vetService.GetVetByIdAsync(id);
            if (veterinarian != null) return Ok(veterinarian);
            return NotFound("Veterinarian with this id isn't exist");
        }

        [HttpGet("GetAllVets")]
        public async Task<IActionResult> GetAllVets()
        {
            var veterinarians = await vetService.GetAllVetsAsync();
            return Ok(veterinarians);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateVet/{id}")]
        public async Task<IActionResult> UpdateVet(string id, UpdateVeterinarianDto vet)
        {
            var res = await vetService.UpdateVetAsync(id, vet);
            if (res == null) return NotFound("Incorrect id");
            return Ok(res);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteVet/{id}")]
        public async Task<IActionResult> DeleteVet(string id)
        {
            var res = await vetService.DeleteVetAsync(id);
            if (res) return Ok();
            return NotFound("Incorrect Id");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AddVet")]
        public async Task<IActionResult> AddVeterinarian(CreateVeterinarianDto veterinarian)
        {
            var created = await vetService.CreateVetAsync(veterinarian);
            return Created("Veterinarians", created);
        }
    }
}
