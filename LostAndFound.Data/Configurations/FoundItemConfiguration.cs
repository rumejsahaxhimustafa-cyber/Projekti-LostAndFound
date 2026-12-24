
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LostAndFound.Domain.Entities;

namespace LostAndFound.Data.Configurations;

public class FoundItemConfiguration
    : IEntityTypeConfiguration<FoundItem>
{
    public void Configure(EntityTypeBuilder<FoundItem> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(f => f.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(f => f.Location)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.ImageUrl)
            .HasMaxLength(500);

        builder.Property(f => f.Status)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasOne(f => f.User)
            .WithMany(u => u.FoundItems)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Category)
            .WithMany(c => c.FoundItems)
            .HasForeignKey(f => f.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
