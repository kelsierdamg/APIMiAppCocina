using Microsoft.AspNetCore.Mvc;

namespace APIMiAppCocina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ValoracionesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ValoracionesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetValoraciones()
        {
            var valoraciones = _context.Valoraciones.ToList();
            return Ok(valoraciones);
        }


        [HttpPost]
        public IActionResult PostValoracion(Valoracion valoracion)
        {
            // 1. Comprobar si ya existe una valoración de este usuario a este usuario
            var existente = _context.Valoraciones
                .FirstOrDefault(v =>
                    v.UsuarioValoradoId == valoracion.UsuarioValoradoId &&
                    v.UsuarioQueValoraId == valoracion.UsuarioQueValoraId);

            if (existente != null)
            {
                // Si ya existe, actualizamos la puntuación
                existente.Puntuacion = valoracion.Puntuacion;
            }
            else
            {
                // Si no existe, la insertamos
                _context.Valoraciones.Add(valoracion);
            }

            _context.SaveChanges();

            // 2. Recalcular media y número de valoraciones
            var valoraciones = _context.Valoraciones
                .Where(v => v.UsuarioValoradoId == valoracion.UsuarioValoradoId)
                .ToList();

            double media = valoraciones.Average(v => v.Puntuacion);
            int total = valoraciones.Count;

            var usuario = _context.Usuarios.Find(valoracion.UsuarioValoradoId);
            usuario.ValoracionMedia = media;
            usuario.NumeroValoraciones = total;

            _context.SaveChanges();

            return Ok(new
            {
                media,
                total
            });
        }
    }
}
