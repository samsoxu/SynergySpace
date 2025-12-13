using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using MainApp.Models;

namespace MainApp.Data;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSets will be added here as we create models
    // Example: public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the Identity model schema if needed using the Fluent API
        // For example, to change table names or column lengths:
        // builder.Entity<ApplicationUser>(b => b.ToTable("Users"));
    }
}