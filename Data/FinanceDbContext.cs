using System.Linq;
using FinanceWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceWebApp.Data;

public class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();

        modelBuilder.Entity<Expense>()
            .HasOne(e => e.User).WithMany(u => u.Expenses).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Expense>()
            .HasOne(e => e.Category).WithMany(c => c.Expenses).HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public static class DbInitializer
{
    public static void Seed(FinanceDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.Add(new User { Username = "demo", Password = "demo", Email = "demo@example.com" });
            db.SaveChanges();
        }

        if (!db.Categories.Any())
        {
            db.Categories.AddRange(
                new Category { Name = "Food" },
                new Category { Name = "Transport" },
                new Category { Name = "Utilities" },
                new Category { Name = "Health" },
                new Category { Name = "Entertainment" }
            );
            db.SaveChanges();
        }
    }
}
