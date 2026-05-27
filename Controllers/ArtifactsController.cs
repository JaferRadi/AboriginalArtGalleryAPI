using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AboriginalArtGalleryAPI.Data;
using AboriginalArtGalleryAPI.Models;

namespace AboriginalArtGalleryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtifactsController : ControllerBase
    {
        private readonly GalleryContext _context;

        public ArtifactsController(GalleryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Artifact>>> GetArtifacts()
        {
            return await _context.Artifacts.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Artifact>> CreateArtifact(Artifact artifact)
        {
            _context.Artifacts.Add(artifact);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetArtifacts), new { id = artifact.Id }, artifact);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArtifact(int id)
        {
            var artifact = await _context.Artifacts.FindAsync(id);

            if (artifact == null)
            {
                return NotFound();
            }

            _context.Artifacts.Remove(artifact);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}