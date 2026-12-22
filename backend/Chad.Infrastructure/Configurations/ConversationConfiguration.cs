using Chad.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chad.Infrastructure.Configurations;

public class ConversationConfiguration: IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Label).IsRequired();

        // Mesmo usuário não pode repetir o Label da conversa, mas múltiplos podem
        builder.HasIndex(e => new { e.Label, e.ProfileId }).IsUnique();

        builder.HasOne(e => e.Profile)
            .WithMany()
            .HasForeignKey(e => e.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.CurrentModel)
            .WithMany()
            .HasForeignKey(e => e.CurrentModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.CurrentLeaf)
            .WithMany()
            .HasForeignKey(e => e.CurrentLeafId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
