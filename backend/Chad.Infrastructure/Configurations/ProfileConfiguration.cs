using Chad.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chad.Infrastructure.Configurations;

public class ProfileConfiguration: IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.ToTable("Profiles");

        builder.HasKey(e => e.Id);
        builder.HasIndex(e => e.Name)
            .IsUnique();


        builder.Property(e => e.Name).IsRequired();
    }
}
