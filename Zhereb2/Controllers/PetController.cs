using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Zhereb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PetController(IPetService petService) : ControllerBase
    {
        [HttpGet("GetPet/{id}")]
        public async Task<IActionResult> GetPet(string id)
        {
            var pet = await petService.GetPetByIdAsync(id);
            if (pet != null) return Ok(pet);
            return NotFound("Pet with this id isn't exist");
        }

        [HttpGet("GetAllPets")]
        public async Task<IActionResult> GetAllPets()
        {
            var pets = await petService.GetAllPetsAsync();
            return Ok(pets);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdatePet/{id}")]
        public async Task<IActionResult> UpdatePet(string id, UpdatePetDto pet)
        {
            var res = await petService.UpdatePetAsync(id, pet);
            if (res == null) return NotFound("Pet with this id isn't exist");
            return Ok(res);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeletePet/{id}")]
        public async Task<IActionResult> DeletePet(string id)
        {
            var res = await petService.DeletePetAsync(id);
            if (res) return Ok();
            return NotFound("Incorrect Id");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AddPet")]
        public async Task<IActionResult> AddPet(CreatePetDto pet)
        {
            var created = await petService.CreatePetAsync(pet);
            return Created("Pets", created);
        }
    }
}
