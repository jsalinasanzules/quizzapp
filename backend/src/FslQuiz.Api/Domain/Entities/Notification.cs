using FslQuiz.Api.Domain.Enums;

namespace FslQuiz.Api.Domain.Entities;

public class Notification
{
    public Guid Id { get; set; }

    public Guid AttemptId { get; set; }

    public Attempt Attempt { get; set; } = null!;

    public string RecipientEmail { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Body { get; set; } = null!;

    public NotificationStatus Status { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset? ProcessedAtUtc { get; set; }

    public string? ErrorMessage { get; set; }
}
