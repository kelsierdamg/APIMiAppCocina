using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIMiAppCocina
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserSkinsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UserSkinsController(AppDbContext context) => _context = context;

        [HttpGet("user/{usuarioId}")]
        public async Task<IActionResult> GetUserSkins(int usuarioId)
        {
            var skins = await _context.UserSkins
                .Where(us => us.UsuarioId == usuarioId)
                .Join(_context.Skins,
                      us => us.SkinId,
                      s => s.Id,
                      (us, s) => s)
                .ToListAsync();

            return Ok(skins);
        }

        // POST api/skins/purchase/8/Foto1
        [HttpPost("purchase/{usuarioId}/{skinId}")]
        public async Task<IActionResult> Purchase(int usuarioId, int skinId)
        {
            // Validaciones básicas
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null) return BadRequest("Usuario no encontrado");

            var skin = await _context.Skins.FindAsync(skinId);
            if (skin == null || !skin.Activo)
                return BadRequest("Skin no válida o no disponible");

            bool ya = await _context.UserSkins.AnyAsync(us => us.UsuarioId == usuarioId && us.SkinId == skinId);
            if (ya) return Conflict("Ya comprado");

            // Insertar compra
            var userSkin = new UserSkin { UsuarioId = usuarioId, SkinId = skinId};
            _context.UserSkins.Add(userSkin);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // POST api/skins/activate/8/Foto1/foto
        [HttpPost("activate/{usuarioId}/{skinId}/{tipo}")]
        public async Task<IActionResult> Activate(int usuarioId, int skinId, string tipo)
        {
            var us = await _context.UserSkins.FirstOrDefaultAsync(x => x.UsuarioId == usuarioId && x.SkinId == skinId);
            if (us == null) return BadRequest("Skin no comprada");

            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null) return BadRequest("Usuario no encontrado");

            var skin = await _context.Skins.FindAsync(skinId);
            if (skin == null)
                return BadRequest("Skin no encontrada");

            if (tipo == "foto")
                usuario.Foto = skin.Imagen; // o la ruta real si guardas nombre de archivo
            else if (tipo == "banner")
                usuario.Banner = skin.Imagen; // o la ruta real si guardas nombre de archivo
            else
                return BadRequest("Tipo inválido");

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
