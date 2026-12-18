using Chad.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chad.Infrastructure.Configurations;

public class ModelConfiguration: IEntityTypeConfiguration<Model>
{
    public void Configure(EntityTypeBuilder<Model> builder)
    {
        builder.ToTable("Models", table =>
            table.HasCheckConstraint("CK_Models_Priority_NonNegative", "Priority >= 0"));

        builder.HasKey(e => e.Id);

        builder.Property(e => e.BaseUrl).IsRequired();
        builder.Property(e => e.ModelName).IsRequired();
        builder.Property(e => e.ModelLabel).IsRequired(false);
        builder.Property(e => e.EncryptedApiKey).IsRequired();
        builder.Property(e => e.Priority).IsRequired().HasDefaultValue(0);
        builder.Property(e => e.IsActive).IsRequired();

        builder.HasMany<Conversation>()
            .WithOne(e => e.DefaultModel)
            .HasForeignKey(e => e.DefaultModelId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Profile>()
            .WithMany()
            .HasForeignKey(e => e.ProfileId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(e => e.ModelLabel)
            .IsUnique();
    }
}
