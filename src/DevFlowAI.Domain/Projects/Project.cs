using DevFlowAI.Domain.Common;

namespace DevFlowAI.Domain.Projects;

public sealed class Project : Entity
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 2000;

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public bool IsArchived { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ArchivedAt { get; private set; }

    // Construtor sem parâmetros reservado ao EF Core.
    private Project()
    {
    }

    public static Project Create(string name, string? description, DateTimeOffset now) =>
        new()
        {
            Name = Guard.Required(name, "Project.Name", NameMaxLength),
            Description = Guard.Optional(description, "Project.Description", DescriptionMaxLength),
            CreatedAt = now,
        };

    public void Update(string name, string? description)
    {
        if (IsArchived)
        {
            throw new DomainException("Project.Archived", "An archived project cannot be edited.");
        }

        // Valida tudo antes de alterar, para nunca ficar a meio.
        var newName = Guard.Required(name, "Project.Name", NameMaxLength);
        var newDescription = Guard.Optional(description, "Project.Description", DescriptionMaxLength);

        Name = newName;
        Description = newDescription;
    }

    public void Archive(DateTimeOffset now)
    {
        if (IsArchived)
        {
            throw new DomainException("Project.AlreadyArchived", "The project is already archived.");
        }

        IsArchived = true;
        ArchivedAt = now;
    }

    public void Restore()
    {
        if (!IsArchived)
        {
            throw new DomainException("Project.NotArchived", "The project is not archived.");
        }

        IsArchived = false;
        ArchivedAt = null;
    }
}
