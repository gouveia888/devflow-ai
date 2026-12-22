using DevFlowAI.Domain.Common;

namespace DevFlowAI.Domain.Backlog;

public sealed class UserStory : Entity
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 4000;

    public Guid EpicId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private UserStory()
    {
    }

    public static UserStory Create(Guid epicId, string title, string? description, DateTimeOffset now) =>
        new()
        {
            EpicId = Guard.NotEmpty(epicId, "UserStory.EpicId"),
            Title = Guard.Required(title, "UserStory.Title", TitleMaxLength),
            Description = Guard.Optional(description, "UserStory.Description", DescriptionMaxLength),
            CreatedAt = now,
        };

    public void Update(string title, string? description)
    {
        var newTitle = Guard.Required(title, "UserStory.Title", TitleMaxLength);
        var newDescription = Guard.Optional(description, "UserStory.Description", DescriptionMaxLength);

        Title = newTitle;
        Description = newDescription;
    }
}
