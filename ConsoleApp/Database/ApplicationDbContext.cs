using ConsoleApp.Domain;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace ConsoleApp.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Dish> Dishes { get; set; }
    public DbSet<Order> Orders { get; set; }


    protected override void OnModelCreating(ModelBuilder optionsBuilder)
    {
        optionsBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
