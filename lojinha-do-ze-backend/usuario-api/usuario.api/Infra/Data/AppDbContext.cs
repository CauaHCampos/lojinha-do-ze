using Microsoft.EntityFrameworkCore;
using usuario.api.Domain.Entities;
using usuario.api.Infra.Data.Configurations;

namespace usuario.api.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<UsuarioEntity> Usuarios { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UsuarioEntityConfiguration());
        }
    }
}
