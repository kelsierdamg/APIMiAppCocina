using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIMiAppCocina.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LikesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/likes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Like>>> GetLikes()
        {
            return await _context.Likes.ToListAsync();
        }

        // GET: api/likes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Like>> GetLike(int id)
        {
            var like = await _context.Likes.FindAsync(id);

            if (like == null)
                return NotFound();

            return like;
        }

        // GET: api/likes/usuario/5
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<Like>>> GetLikesUsuario(int usuarioId)
        {
            var likes = await _context.Likes
                .Where(l => l.UsuarioId == usuarioId)
                .ToListAsync();

            return likes;
        }


        // POST: api/likes
        [HttpPost]
        public async Task<ActionResult<Like>> PostLike(Like like)
        {
            _context.Likes.Add(like);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLike), new { id = like.Id }, like);
        }

        // DELETE: api/likes/5
        [HttpDelete]
        public async Task<IActionResult> DeleteLike(int usuarioId, int recetaId)
        {
            var like = await _context.Likes
                .FirstOrDefaultAsync(l => l.UsuarioId == usuarioId && l.RecetaId == recetaId);

            if (like == null)
                return NotFound();

            _context.Likes.Remove(like);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
