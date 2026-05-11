using Microsoft.EntityFrameworkCore;
using waPWS2026Blazor.Components.Pages;

namespace waPWS2026Blazor.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions <ApplicationDbContext> options): base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Comentario> TbComentarios { get; set; }

    }
}
