using BookStore.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Database.Configuration;

public class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
{
    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .HasMaxLength(Publisher.Constraints.Name.MaxLength);

        builder.Property(p => p.Address)
            .HasMaxLength(Publisher.Constraints.Address.MaxLength);
        
        builder.Property(p => p.Website)
            .HasMaxLength(512)
            .IsRequired(false);

        builder.HasMany(p => p.Books)
            .WithOne(b => b.Publisher)
            .HasForeignKey(b => b.PublisherId);
    }
}
