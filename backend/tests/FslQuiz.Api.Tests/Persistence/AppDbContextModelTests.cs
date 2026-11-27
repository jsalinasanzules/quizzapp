using FslQuiz.Api.Domain.Entities;
using FslQuiz.Api.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FslQuiz.Api.Tests.Persistence;

public class AppDbContextModelTests
{
    private const string PlaceholderConnectionString =
        "Host=localhost;Port=5432;Database=fslquiz;Username=postgres";

    private static readonly Type[] EntityTypes =
    [
        typeof(Profile),
        typeof(Quiz),
        typeof(Question),
        typeof(Option),
        typeof(Attempt),
        typeof(AttemptAnswer),
        typeof(Notification)
    ];

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(PlaceholderConnectionString)
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public void Model_ContainsAllSevenEntityTypes()
    {
        using var context = CreateContext();

        var entityTypes = context.Model.GetEntityTypes().Select(e => e.ClrType).ToHashSet();

        Assert.Equal(7, entityTypes.Count);
        foreach (var entityType in EntityTypes)
        {
            Assert.Contains(entityType, entityTypes);
        }
    }

    [Fact]
    public void EntityKeys_AreGuidIds()
    {
        using var context = CreateContext();

        foreach (var clrType in EntityTypes)
        {
            var entityType = context.Model.FindEntityType(clrType);
            Assert.NotNull(entityType);

            var primaryKey = entityType!.FindPrimaryKey();
            Assert.NotNull(primaryKey);

            var property = Assert.Single(primaryKey!.Properties);
            Assert.Equal("Id", property.Name);
            Assert.Equal(typeof(Guid), property.ClrType);
        }
    }

    [Fact]
    public void UniqueIndexes_AreConfigured()
    {
        using var context = CreateContext();

        AssertUniqueIndex(context, typeof(Profile), nameof(Profile.SupabaseUserId));
        AssertUniqueIndex(context, typeof(Question), nameof(Question.QuizId), nameof(Question.Order));
        AssertUniqueIndex(context, typeof(Option), nameof(Option.QuestionId), nameof(Option.Order));
        AssertUniqueIndex(context, typeof(AttemptAnswer), nameof(AttemptAnswer.AttemptId), nameof(AttemptAnswer.QuestionId));
        AssertUniqueIndex(context, typeof(Notification), nameof(Notification.AttemptId));
    }

    [Fact]
    public void NonUniqueIndexes_AreConfigured()
    {
        using var context = CreateContext();

        AssertNonUniqueIndex(context, typeof(Quiz), nameof(Quiz.CreatorId));
        AssertNonUniqueIndex(context, typeof(Attempt), nameof(Attempt.ParticipantId), nameof(Attempt.StartedAtUtc));
        AssertNonUniqueIndex(context, typeof(Notification), nameof(Notification.Status), nameof(Notification.CreatedAtUtc));
    }

    [Fact]
    public void DeleteBehaviors_AreExplicit()
    {
        using var context = CreateContext();

        AssertDeleteBehavior<Question>(context, nameof(Question.QuizId), DeleteBehavior.Cascade);
        AssertDeleteBehavior<Option>(context, nameof(Option.QuestionId), DeleteBehavior.Cascade);

        AssertDeleteBehavior<Quiz>(context, nameof(Quiz.CreatorId), DeleteBehavior.Restrict);
        AssertDeleteBehavior<Attempt>(context, nameof(Attempt.ParticipantId), DeleteBehavior.Restrict);
        AssertDeleteBehavior<Attempt>(context, nameof(Attempt.QuizId), DeleteBehavior.Restrict);

        AssertDeleteBehavior<AttemptAnswer>(context, nameof(AttemptAnswer.AttemptId), DeleteBehavior.Cascade);
        AssertDeleteBehavior<AttemptAnswer>(context, nameof(AttemptAnswer.QuestionId), DeleteBehavior.Restrict);
        AssertDeleteBehavior<AttemptAnswer>(context, nameof(AttemptAnswer.SelectedOptionId), DeleteBehavior.Restrict);

        AssertDeleteBehavior<Notification>(context, nameof(Notification.AttemptId), DeleteBehavior.Cascade);
    }

    [Fact]
    public void NotificationAttempt_IsOneToOne()
    {
        using var context = CreateContext();

        var notificationType = context.Model.FindEntityType(typeof(Notification));
        Assert.NotNull(notificationType);

        var foreignKey = Assert.Single(notificationType!.GetForeignKeys());
        Assert.True(foreignKey.IsUnique);

        var attemptNavigation = Assert.Single(notificationType.GetNavigations());
        Assert.Equal(nameof(Notification.Attempt), attemptNavigation.Name);
        Assert.False(attemptNavigation.IsCollection);

        var attemptType = context.Model.FindEntityType(typeof(Attempt));
        var notificationNavigation = Assert.Single(
            attemptType!.GetNavigations(),
            n => n.Name == nameof(Attempt.Notification));
        Assert.False(notificationNavigation.IsCollection);
    }

    [Fact]
    public void EnumProperties_AreStoredAsBoundedStrings()
    {
        using var context = CreateContext();

        AssertEnumStoredAsString(context, typeof(Profile), nameof(Profile.Role));
        AssertEnumStoredAsString(context, typeof(Attempt), nameof(Attempt.Status));
        AssertEnumStoredAsString(context, typeof(Notification), nameof(Notification.Status));
    }

    [Fact]
    public void Percentage_UsesPrecisionAndScale()
    {
        using var context = CreateContext();

        var property = context.Model.FindEntityType(typeof(Attempt))!.FindProperty(nameof(Attempt.Percentage));

        Assert.NotNull(property);
        Assert.Equal(5, property!.GetPrecision());
        Assert.Equal(2, property.GetScale());
    }

    [Fact]
    public void CreateScript_ContainsTablesAndIndexes()
    {
        using var context = CreateContext();

        var script = context.Database.GenerateCreateScript();

        Assert.False(string.IsNullOrWhiteSpace(script));

        string[] tables =
        [
            "Profiles",
            "Quizzes",
            "Questions",
            "Options",
            "Attempts",
            "AttemptAnswers",
            "Notifications"
        ];

        foreach (var table in tables)
        {
            Assert.Contains($"CREATE TABLE \"{table}\"", script);
        }

        string[] indexes =
        [
            "IX_Profiles_SupabaseUserId",
            "IX_Questions_QuizId_Order",
            "IX_Options_QuestionId_Order",
            "IX_AttemptAnswers_AttemptId_QuestionId",
            "IX_Notifications_AttemptId",
            "IX_Quizzes_CreatorId",
            "IX_Attempts_ParticipantId_StartedAtUtc",
            "IX_Notifications_Status_CreatedAtUtc"
        ];

        foreach (var index in indexes)
        {
            Assert.Contains(index, script);
        }
    }

    private static void AssertUniqueIndex(AppDbContext context, Type entityType, params string[] propertyNames)
    {
        var type = context.Model.FindEntityType(entityType);
        Assert.NotNull(type);

        var index = type!.GetIndexes()
            .SingleOrDefault(i => i.IsUnique &&
                i.Properties.Select(p => p.Name).SequenceEqual(propertyNames));

        Assert.NotNull(index);
    }

    private static void AssertNonUniqueIndex(AppDbContext context, Type entityType, params string[] propertyNames)
    {
        var type = context.Model.FindEntityType(entityType);
        Assert.NotNull(type);

        var index = type!.GetIndexes()
            .SingleOrDefault(i => !i.IsUnique &&
                i.Properties.Select(p => p.Name).SequenceEqual(propertyNames));

        Assert.NotNull(index);
    }

    private static void AssertDeleteBehavior<TEntity>(
        AppDbContext context,
        string foreignKeyPropertyName,
        DeleteBehavior expected)
    {
        var entityType = context.Model.FindEntityType(typeof(TEntity));
        Assert.NotNull(entityType);

        var foreignKey = entityType!.GetForeignKeys()
            .SingleOrDefault(fk => fk.Properties.Any(p => p.Name == foreignKeyPropertyName));

        Assert.NotNull(foreignKey);
        Assert.Equal(expected, foreignKey!.DeleteBehavior);
    }

    private static void AssertEnumStoredAsString(
        AppDbContext context,
        Type entityType,
        string propertyName)
    {
        var property = context.Model.FindEntityType(entityType)!.FindProperty(propertyName);
        Assert.NotNull(property);

        var converter = property!.GetValueConverter() ?? property.GetTypeMapping().Converter;
        Assert.NotNull(converter);
        Assert.Equal(typeof(string), converter!.ProviderClrType);
        Assert.Equal(20, property.GetMaxLength());
    }
}
