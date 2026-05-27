using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AboriginalArtGalleryAPI.Data;
using AboriginalArtGalleryAPI.Models;

namespace AboriginalArtGalleryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExhibitionsController : ControllerBase
    {
        private readonly GalleryContext _context;

        public ExhibitionsController(GalleryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Exhibition>>> GetExhibitions()
        {
            return await _context.Exhibitions.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Exhibition>> CreateExhibition(Exhibition exhibition)
        {
            _context.Exhibitions.Add(exhibition);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetExhibitions), new { id = exhibition.Id }, exhibition);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExhibition(int id)
        {
            var exhibition = await _context.Exhibitions.FindAsync(id);

            if (exhibition == null)
            {
                return NotFound();
            }

            _context.Exhibitions.Remove(exhibition);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}