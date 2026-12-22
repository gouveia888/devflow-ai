using DevFlowAI.Domain.Common;
using DevFlowAI.Domain.Projects;

namespace DevFlowAI.Domain.Tests;

public class ProjectTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 22, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_WithValidData_TrimsTextAndStartsActive()
    {
        var project = Project.Create("  DevFlow  ", "  Plataforma  ", Now);

        Assert.NotEqual(Guid.Empty, project.Id);
        Assert.Equal("DevFlow", project.Name);
        Assert.Equal("Plataforma", project.Description);
        Assert.False(project.IsArchived);
        Assert.Equal(Now, project.CreatedAt);
    }

    [Fact]
    public void Create_WithNullDescription_UsesEmptyDescription()
    {
        var project = Project.Create("DevFlow", null, Now);

        Assert.Equal(string.Empty, project.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithoutName_Throws(string? name)
    {
        var ex = Assert.Throws<DomainException>(() => Project.Create(name!, null, Now));

        Assert.Equal("Project.Name.Required", ex.Code);
    }

    [Fact]
    public void Create_WithTooLongName_Throws()
    {
        var name = new string('a', Project.NameMaxLength + 1);

        var ex = Assert.Throws<DomainException>(() => Project.Create(name, null, Now));

        Assert.Equal("Project.Name.TooLong", ex.Code);
    }

    [Fact]
    public void Update_WithInvalidName_KeepsPreviousValues()
    {
        var project = Project.Create("Original", "Descrição", Now);

        Assert.Throws<DomainException>(() => project.Update("", "Nova descrição"));

        Assert.Equal("Original", project.Name);
        Assert.Equal("Descrição", project.Description);
    }

    [Fact]
    public void Archive_MarksProjectAsArchived()
    {
        var project = Project.Create("DevFlow", null, Now);
        var later = Now.AddDays(1);

        project.Archive(later);

        Assert.True(project.IsArchived);
        Assert.Equal(later, project.ArchivedAt);
    }

    [Fact]
    public void Archive_WhenAlreadyArchived_Throws()
    {
        var project = Project.Create("DevFlow", null, Now);
        project.Archive(Now);

        var ex = Assert.Throws<DomainException>(() => project.Archive(Now));

        Assert.Equal("Project.AlreadyArchived", ex.Code);
    }

    [Fact]
    public void Update_WhenArchived_Throws()
    {
        var project = Project.Create("DevFlow", null, Now);
        project.Archive(Now);

        var ex = Assert.Throws<DomainException>(() => project.Update("Outro", null));

        Assert.Equal("Project.Archived", ex.Code);
    }

    [Fact]
    public void Restore_ReactivatesArchivedProject()
    {
        var project = Project.Create("DevFlow", null, Now);
        project.Archive(Now);

        project.Restore();

        Assert.False(project.IsArchived);
        Assert.Null(project.ArchivedAt);
    }

    [Fact]
    public void Restore_WhenNotArchived_Throws()
    {
        var project = Project.Create("DevFlow", null, Now);

        var ex = Assert.Throws<DomainException>(() => project.Restore());

        Assert.Equal("Project.NotArchived", ex.Code);
    }
}
