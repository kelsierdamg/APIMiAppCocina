using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace APIMiAppCocina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkinsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SkinsController(AppDbContext context) => _context = context;

        // GET api/skins
        [HttpGet]
        public async Task<IActionResult> GetSkins()
        {
            var skins = await _context.Skins
                .Where(s => s.Activo)
                .ToListAsync();

            return Ok(skins);
        }

        // GET api/skins/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSkin(int id)
        {
            var skin = await _context.Skins.FindAsync(id);

            if (skin == null || !skin.Activo)
                return NotFound("Skin no encontrada");

            return Ok(skin);
        }

        // POST api/skins
        [HttpPost]
        public async Task<IActionResult> CreateSkin([FromBody] Skin skin)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Skins.Add(skin);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSkin), new { id = skin.Id }, skin);
        }
    }
}
