using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicAPI.Data;
using VeterinaryClinicAPI.Models;

namespace VeterinaryClinicAPI.Controllers
{
    [Route("api/petprofiles")]
    [ApiController]
    public class PetProfilesController : ControllerBase
    {
        private readonly ClinicDbContext _context;

        public PetProfilesController(ClinicDbContext context)
        {
            _context = context;
        }

        // GET: api/petprofiles/5
        [HttpGet("{petId}")]
        public async Task<ActionResult<PetProfile>> GetPetProfile(int petId)
        {
            var petProfile = await _context.PetProfiles
                .FirstOrDefaultAsync(pp => pp.PetId == petId);

            return petProfile ?? (ActionResult<PetProfile>)NotFound();
        }

        // POST: api/petprofiles
        [HttpPost]
        public async Task<ActionResult<PetProfile>> PostPetProfile(PetProfile petProfile)
        {
            // Check for existing profile
            var existing = await _context.PetProfiles
                .FirstOrDefaultAsync(pp => pp.PetId == petProfile.PetId);

            if (existing != null)
            {
                // Update existing
                existing.VetNotes = petProfile.VetNotes;
                _context.Entry(existing).State = EntityState.Modified;
            }
            else
            {
                // Create new
                _context.PetProfiles.Add(petProfile);
            }

            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPetProfile",
                new { petId = petProfile.PetId }, petProfile);
        }

        // PUT: api/petprofiles/5
        [HttpPut("{petId}")]
        public async Task<IActionResult> PutPetProfile(int petId, PetProfile petProfile)
        {
            if (petId != petProfile.PetId) return BadRequest("Pet ID mismatch");

            var existing = await _context.PetProfiles
                .FirstOrDefaultAsync(pp => pp.PetId == petId);

            if (existing == null) return NotFound();

            existing.VetNotes = petProfile.VetNotes;
            _context.Entry(existing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PetProfileExists(petId)) return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/petprofiles/5
        [HttpDelete("{petId}")]
        public async Task<IActionResult> DeletePetProfile(int petId)
        {
            var petProfile = await _context.PetProfiles
                .FirstOrDefaultAsync(pp => pp.PetId == petId);

            if (petProfile == null) return NotFound();

            _context.PetProfiles.Remove(petProfile);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PetProfileExists(int petId) =>
            _context.PetProfiles.Any(e => e.PetId == petId);
    }
}