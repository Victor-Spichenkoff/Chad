using Chad.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chad.Infrastructure.Configurations;

public class MessageConfiguration: IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Content).IsRequired();
        builder.Property(e => e.Role).IsRequired();
        builder.Property(e => e.PromptTokens).IsRequired(false);
        builder.Property(e => e.CompletionTokens).IsRequired(false);
        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.HasOne(e => e.Conversation)
            .WithMany(e => e.Messages)
            .HasForeignKey(e => e.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.UsedModel)
            .WithMany()
            .HasForeignKey(e => e.UsedModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Parent)
            .WithMany()
            .HasForeignKey(e => e.ParentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
