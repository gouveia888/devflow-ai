using DevFlowAI.Domain.Backlog;
using DevFlowAI.Domain.Common;

namespace DevFlowAI.Domain.Tests;

public class BacklogTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 22, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Epic_Create_WithValidData_Succeeds()
    {
        var projectId = Guid.NewGuid();

        var epic = Epic.Create(projectId, "  Projetos  ", null, Now);

        Assert.Equal(projectId, epic.ProjectId);
        Assert.Equal("Projetos", epic.Title);
        Assert.Equal(string.Empty, epic.Description);
    }

    [Fact]
    public void Epic_Create_WithoutProject_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => Epic.Create(Guid.Empty, "Projetos", null, Now));

        Assert.Equal("Epic.ProjectId.Required", ex.Code);
    }

    [Fact]
    public void Epic_Create_WithoutTitle_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => Epic.Create(Guid.NewGuid(), " ", null, Now));

        Assert.Equal("Epic.Title.Required", ex.Code);
    }

    [Fact]
    public void Epic_Update_ChangesTitleAndDescription()
    {
        var epic = Epic.Create(Guid.NewGuid(), "Antigo", "x", Now);

        epic.Update("Novo", "y");

        Assert.Equal("Novo", epic.Title);
        Assert.Equal("y", epic.Description);
    }

    [Fact]
    public void UserStory_Create_WithValidData_Succeeds()
    {
        var epicId = Guid.NewGuid();

        var story = UserStory.Create(epicId, "Criar projeto", "Como utilizador...", Now);

        Assert.Equal(epicId, story.EpicId);
        Assert.Equal("Criar projeto", story.Title);
    }

    [Fact]
    public void UserStory_Create_WithoutEpic_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => UserStory.Create(Guid.Empty, "Criar projeto", null, Now));

        Assert.Equal("UserStory.EpicId.Required", ex.Code);
    }

    [Fact]
    public void UserStory_Create_WithTooLongTitle_Throws()
    {
        var title = new string('a', UserStory.TitleMaxLength + 1);

        var ex = Assert.Throws<DomainException>(() => UserStory.Create(Guid.NewGuid(), title, null, Now));

        Assert.Equal("UserStory.Title.TooLong", ex.Code);
    }
}
