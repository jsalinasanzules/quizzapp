namespace FslQuiz.Api.Domain.Entities;

public class Quiz
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public Guid CreatorId { get; set; }

    public Profile Creator { get; set; } = null!;

    public bool IsPublished { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }

    public ICollection<Question> Questions { get; set; } = [];

    public ICollection<Attempt> Attempts { get; set; } = [];
}
