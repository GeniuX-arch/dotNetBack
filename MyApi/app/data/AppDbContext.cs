using Microsoft.EntityFrameworkCore;
using App.Modules.Login.Domine.Entities;

namespace App.Data;
public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }


    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
