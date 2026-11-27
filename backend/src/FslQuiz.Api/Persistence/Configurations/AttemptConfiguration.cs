using FslQuiz.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FslQuiz.Api.Persistence.Configurations;

public class AttemptConfiguration : IEntityTypeConfiguration<Attempt>
{
    public void Configure(EntityTypeBuilder<Attempt> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.Percentage)
            .HasPrecision(5, 2);

        builder.Property(a => a.PerformanceMessage)
            .HasMaxLength(500);

        builder.HasOne(a => a.Participant)
            .WithMany(p => p.Attempts)
            .HasForeignKey(a => a.ParticipantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.Answers)
            .WithOne(an => an.Attempt)
            .HasForeignKey(an => an.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => new { a.ParticipantId, a.StartedAtUtc });
    }
}
