
using LostAndFound.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace LostAndFound.Data.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Database Tables

    public DbSet<User> Users { get; set; }

    public DbSet<LostItem> LostItems { get; set; }

    public DbSet<FoundItem> FoundItems { get; set; }

    public DbSet<ItemCategory> Categories { get; set; }

    public DbSet<Claim> Claims { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
    typeof(ApplicationDbContext).Assembly);

        // User Configuration

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Lost Item Relationship

        modelBuilder.Entity<LostItem>()
            .HasOne(l => l.User)
            .WithMany(u => u.LostItems)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LostItem>()
            .HasOne(l => l.Category)
            .WithMany(c => c.LostItems)
            .HasForeignKey(l => l.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Found Item Relationship

        modelBuilder.Entity<FoundItem>()
            .HasOne(f => f.User)
            .WithMany(u => u.FoundItems)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FoundItem>()
            .HasOne(f => f.Category)
            .WithMany(c => c.FoundItems)
            .HasForeignKey(f => f.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Claim Relationships

        modelBuilder.Entity<Claim>()
            .HasOne(c => c.User)
            .WithMany(u => u.Claims)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Claim>()
            .HasOne(c => c.FoundItem)
            .WithMany()
            .HasForeignKey(c => c.FoundItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
