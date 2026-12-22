using DevFlowAI.Domain.Common;

namespace DevFlowAI.Domain.Backlog;

/// <summary>A Task do quadro Kanban (chama-se WorkItem para não colidir com System.Threading.Tasks.Task).</summary>
public sealed class WorkItem : Entity
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 4000;

    // Fluxo permitido: Todo -> InProgress -> InReview -> Done, com recuo para a coluna anterior
    // e reabertura de uma Task concluída (Done -> InProgress).
    private static readonly Dictionary<WorkItemStatus, WorkItemStatus[]> AllowedTransitions = new()
    {
        [WorkItemStatus.Todo] = [WorkItemStatus.InProgress],
        [WorkItemStatus.InProgress] = [WorkItemStatus.Todo, WorkItemStatus.InReview],
        [WorkItemStatus.InReview] = [WorkItemStatus.InProgress, WorkItemStatus.Done],
        [WorkItemStatus.Done] = [WorkItemStatus.InProgress],
    };

    public Guid UserStoryId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public WorkItemPriority Priority { get; private set; }
    public WorkItemStatus Status { get; private set; } = WorkItemStatus.Todo;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    private WorkItem()
    {
    }

    public static WorkItem Create(
        Guid userStoryId,
        string title,
        string? description,
        WorkItemPriority priority,
        DateTimeOffset now) =>
        new()
        {
            UserStoryId = Guard.NotEmpty(userStoryId, "WorkItem.UserStoryId"),
            Title = Guard.Required(title, "WorkItem.Title", TitleMaxLength),
            Description = Guard.Optional(description, "WorkItem.Description", DescriptionMaxLength),
            Priority = Guard.Defined(priority, "WorkItem.Priority"),
            CreatedAt = now,
            UpdatedAt = now,
        };

    public static bool CanTransition(WorkItemStatus from, WorkItemStatus to) =>
        AllowedTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to);

    public void Update(string title, string? description, WorkItemPriority priority, DateTimeOffset now)
    {
        var newTitle = Guard.Required(title, "WorkItem.Title", TitleMaxLength);
        var newDescription = Guard.Optional(description, "WorkItem.Description", DescriptionMaxLength);
        var newPriority = Guard.Defined(priority, "WorkItem.Priority");

        Title = newTitle;
        Description = newDescription;
        Priority = newPriority;
        UpdatedAt = now;
    }

    public void MoveTo(WorkItemStatus target, DateTimeOffset now)
    {
        if (!CanTransition(Status, target))
        {
            throw new DomainException(
                "WorkItem.InvalidTransition",
                $"A work item cannot move from {Status} to {target}.");
        }

        Status = target;
        UpdatedAt = now;
        CompletedAt = target == WorkItemStatus.Done ? now : null;
    }
}
