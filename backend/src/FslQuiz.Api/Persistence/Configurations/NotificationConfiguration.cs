using FslQuiz.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FslQuiz.Api.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(n => n.Id);

        builder.Property(n => n.RecipientEmail)
            .HasMaxLength(320)
            .IsRequired();

        builder.Property(n => n.Subject)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(n => n.Body)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(n => n.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(n => n.ErrorMessage)
            .HasMaxLength(2000);

        builder.HasOne(n => n.Attempt)
            .WithOne(a => a.Notification)
            .HasForeignKey<Notification>(n => n.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(n => n.AttemptId)
            .IsUnique();

        builder.HasIndex(n => new { n.Status, n.CreatedAtUtc });
    }
}
