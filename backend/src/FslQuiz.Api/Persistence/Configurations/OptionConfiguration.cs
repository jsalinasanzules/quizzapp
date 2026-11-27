using FslQuiz.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FslQuiz.Api.Persistence.Configurations;

public class OptionConfiguration : IEntityTypeConfiguration<Option>
{
    public void Configure(EntityTypeBuilder<Option> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Text)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasIndex(o => new { o.QuestionId, o.Order })
            .IsUnique();
    }
}
