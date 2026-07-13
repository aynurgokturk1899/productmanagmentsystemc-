using Microsoft.EntityFrameworkCore;
using MyMiniProject.Entities;

namespace MyMiniProject.DataAccess;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
