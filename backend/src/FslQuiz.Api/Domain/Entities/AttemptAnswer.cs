namespace FslQuiz.Api.Domain.Entities;

public class AttemptAnswer
{
    public Guid Id { get; set; }

    public Guid AttemptId { get; set; }

    public Attempt Attempt { get; set; } = null!;

    public Guid QuestionId { get; set; }

    public Question Question { get; set; } = null!;

    public Guid? SelectedOptionId { get; set; }

    public Option? SelectedOption { get; set; }

    public bool IsCorrect { get; set; }
}
