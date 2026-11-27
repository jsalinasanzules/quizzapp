namespace FslQuiz.Api.Domain.Entities;

public class Question
{
    public Guid Id { get; set; }

    public Guid QuizId { get; set; }

    public Quiz Quiz { get; set; } = null!;

    public string Text { get; set; } = null!;

    public int Order { get; set; }

    public string? Explanation { get; set; }

    public ICollection<Option> Options { get; set; } = [];
}
