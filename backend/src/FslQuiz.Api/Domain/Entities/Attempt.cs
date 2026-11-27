using FslQuiz.Api.Domain.Enums;

namespace FslQuiz.Api.Domain.Entities;

public class Attempt
{
    public Guid Id { get; set; }

    public Guid QuizId { get; set; }

    public Quiz Quiz { get; set; } = null!;

    public Guid ParticipantId { get; set; }

    public Profile Participant { get; set; } = null!;

    public AttemptStatus Status { get; set; }

    public DateTimeOffset StartedAtUtc { get; set; }

    public DateTimeOffset? CompletedAtUtc { get; set; }

    public int Score { get; set; }

    public int MaxScore { get; set; }

    public decimal Percentage { get; set; }

    public string? PerformanceMessage { get; set; }

    public ICollection<AttemptAnswer> Answers { get; set; } = [];

    public Notification? Notification { get; set; }
}
