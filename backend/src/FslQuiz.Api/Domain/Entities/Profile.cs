using FslQuiz.Api.Domain.Enums;

namespace FslQuiz.Api.Domain.Entities;

public class Profile
{
    public Guid Id { get; set; }

    public Guid SupabaseUserId { get; set; }

    public string Email { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public UserRole Role { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<Quiz> CreatedQuizzes { get; set; } = [];

    public ICollection<Attempt> Attempts { get; set; } = [];
}
