using Chad.Domain.Entities;
using Chad.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chad.Infrastructure.Configurations;

public class UserConfiguration: IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Email)
            .HasConversion(
                email => email.Value,
                value => new Email(value))
            .IsRequired();

        builder.Property(e => e.PasswordHash).IsRequired();
    }
}
