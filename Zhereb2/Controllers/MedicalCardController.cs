using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Zhereb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MedicalCardController(IEntryService entryService) : ControllerBase
    {
        [HttpGet("GetMedicalCard/{id}")]
        public async Task<IActionResult> GetMedicalCard(string id)
        {
            var entry = await entryService.GetEntryByIdAsync(id);
            if (entry != null) return Ok(entry);
            return NotFound("Medical card with this id isn't exist");
        }

        [HttpGet("GetAllEntries")]
        public async Task<IActionResult> GetAllEntries()
        {
            var entries = await entryService.GetAllEntriesAsync();
            return Ok(entries);
        }

        [HttpGet("GetEntriesByVet/{id}")]
        public async Task<IActionResult> GetEntriesByVet(string id)
        {
            var entries = await entryService.GetEntriesByVetAsync(id);
            return Ok(entries);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateMedicalCard/{id}")]
        public async Task<IActionResult> UpdateMedicalCard(string id, UpdateMedicalCardEntryDto entry)
        {
            var res = await entryService.UpdateEntryAsync(id, entry);
            if (res == null) return NotFound("Incorrect id");
            return Ok(res);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteMedicalCard/{id}")]
        public async Task<IActionResult> DeleteMedicalCard(string id)
        {
            var res = await entryService.DeleteEntryAsync(id);
            if (res) return Ok();
            return NotFound("Incorrect Id");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AddMedicalCard")]
        public async Task<IActionResult> AddMedicalCard(CreateMedicalCardEntryDto entry)
        {
            var (success, error, res) = await entryService.CreateEntryAsync(entry);
            if (!success) return BadRequest(error);
            return Created("Veterinarians", res);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("Vaccinate/{id}")]
        public async Task<IActionResult> Vaccinate(string id)
        {
            var res = await entryService.VaccinateAsync(id);
            if (!res.success) return BadRequest(res.error);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("AppointmentPrice/{id}")]
        public async Task<IActionResult> AppointmentPrice(string id, double price, string? diagnosis, string? reccomendations)
        {
            var res = await entryService.AppointmentPriceAsync(id, price, diagnosis, reccomendations);
            if (!res.success)
            {
                if (res.error == "Incorrect id") return NotFound(res.error);
                return BadRequest(res.error);
            }
            return Ok();
        }
    }
}
