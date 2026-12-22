using DevFlowAI.Domain.Common;

namespace DevFlowAI.Domain.Backlog;

public sealed class Epic : Entity
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 4000;

    public Guid ProjectId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private Epic()
    {
    }

    public static Epic Create(Guid projectId, string title, string? description, DateTimeOffset now) =>
        new()
        {
            ProjectId = Guard.NotEmpty(projectId, "Epic.ProjectId"),
            Title = Guard.Required(title, "Epic.Title", TitleMaxLength),
            Description = Guard.Optional(description, "Epic.Description", DescriptionMaxLength),
            CreatedAt = now,
        };

    public void Update(string title, string? description)
    {
        var newTitle = Guard.Required(title, "Epic.Title", TitleMaxLength);
        var newDescription = Guard.Optional(description, "Epic.Description", DescriptionMaxLength);

        Title = newTitle;
        Description = newDescription;
    }
}
