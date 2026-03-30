using Microsoft.EntityFrameworkCore;
namespace APIMiAppCocina
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Receta> Recetas { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Valoracion> Valoraciones { get; set; }
        public DbSet<Skin> Skins { get; set; }
        public DbSet<UserSkin> UserSkins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserSkin>()
                .HasKey(us => new { us.UsuarioId, us.SkinId });

            base.OnModelCreating(modelBuilder);
        }
    }
}
