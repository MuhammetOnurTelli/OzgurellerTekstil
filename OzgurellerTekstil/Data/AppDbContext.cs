using Microsoft.EntityFrameworkCore;
using OzgurlerTekstil.Models;

namespace OzgurlerTekstil.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
}