using Microsoft.EntityFrameworkCore;
using primeraApi.Models.entity;

namespace primeraApi.Data;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Usuario> Usuario { get; set; }


}
