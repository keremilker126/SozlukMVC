using Microsoft.EntityFrameworkCore;

namespace SozlukMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Örnek tablo: Kelimeler
        public DbSet<Kelime> Kelimeler { get; set; }
    }

    
}
