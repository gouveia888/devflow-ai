using DevFlowAI.Domain.Backlog;
using DevFlowAI.Domain.Common;

namespace DevFlowAI.Domain.Tests;

public class WorkItemTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 22, 12, 0, 0, TimeSpan.Zero);

    private static WorkItem NewItem() =>
        WorkItem.Create(Guid.NewGuid(), "Implementar CRUD", null, WorkItemPriority.Medium, Now);

    [Fact]
    public void Create_StartsAsTodo()
    {
        var item = NewItem();

        Assert.Equal(WorkItemStatus.Todo, item.Status);
        Assert.Equal(Now, item.CreatedAt);
        Assert.Equal(Now, item.UpdatedAt);
        Assert.Null(item.CompletedAt);
    }

    [Fact]
    public void Create_WithoutUserStory_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => WorkItem.Create(Guid.Empty, "Título", null, WorkItemPriority.Low, Now));

        Assert.Equal("WorkItem.UserStoryId.Required", ex.Code);
    }

    [Fact]
    public void Create_WithInvalidPriority_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => WorkItem.Create(Guid.NewGuid(), "Título", null, (WorkItemPriority)99, Now));

        Assert.Equal("WorkItem.Priority.Invalid", ex.Code);
    }

    [Theory]
    [InlineData(WorkItemStatus.Todo, WorkItemStatus.InProgress)]
    [InlineData(WorkItemStatus.InProgress, WorkItemStatus.Todo)]
    [InlineData(WorkItemStatus.InProgress, WorkItemStatus.InReview)]
    [InlineData(WorkItemStatus.InReview, WorkItemStatus.InProgress)]
    [InlineData(WorkItemStatus.InReview, WorkItemStatus.Done)]
    [InlineData(WorkItemStatus.Done, WorkItemStatus.InProgress)]
    public void CanTransition_AllowedMoves_ReturnsTrue(WorkItemStatus from, WorkItemStatus to)
    {
        Assert.True(WorkItem.CanTransition(from, to));
    }

    [Theory]
    [InlineData(WorkItemStatus.Todo, WorkItemStatus.Todo)]
    [InlineData(WorkItemStatus.Todo, WorkItemStatus.InReview)]
    [InlineData(WorkItemStatus.Todo, WorkItemStatus.Done)]
    [InlineData(WorkItemStatus.InProgress, WorkItemStatus.InProgress)]
    [InlineData(WorkItemStatus.InProgress, WorkItemStatus.Done)]
    [InlineData(WorkItemStatus.InReview, WorkItemStatus.Todo)]
    [InlineData(WorkItemStatus.InReview, WorkItemStatus.InReview)]
    [InlineData(WorkItemStatus.Done, WorkItemStatus.Todo)]
    [InlineData(WorkItemStatus.Done, WorkItemStatus.InReview)]
    [InlineData(WorkItemStatus.Done, WorkItemStatus.Done)]
    public void CanTransition_ForbiddenMoves_ReturnsFalse(WorkItemStatus from, WorkItemStatus to)
    {
        Assert.False(WorkItem.CanTransition(from, to));
    }

    [Fact]
    public void MoveTo_InvalidTransition_ThrowsAndKeepsStatus()
    {
        var item = NewItem();

        var ex = Assert.Throws<DomainException>(() => item.MoveTo(WorkItemStatus.Done, Now.AddHours(1)));

        Assert.Equal("WorkItem.InvalidTransition", ex.Code);
        Assert.Equal(WorkItemStatus.Todo, item.Status);
        Assert.Equal(Now, item.UpdatedAt);
    }

    [Fact]
    public void MoveTo_FullFlow_SetsCompletedAtWhenDone()
    {
        var item = NewItem();
        var done = Now.AddHours(3);

        item.MoveTo(WorkItemStatus.InProgress, Now.AddHours(1));
        item.MoveTo(WorkItemStatus.InReview, Now.AddHours(2));
        item.MoveTo(WorkItemStatus.Done, done);

        Assert.Equal(WorkItemStatus.Done, item.Status);
        Assert.Equal(done, item.CompletedAt);
        Assert.Equal(done, item.UpdatedAt);
    }

    [Fact]
    public void MoveTo_ReopeningDoneItem_ClearsCompletedAt()
    {
        var item = NewItem();
        item.MoveTo(WorkItemStatus.InProgress, Now.AddHours(1));
        item.MoveTo(WorkItemStatus.InReview, Now.AddHours(2));
        item.MoveTo(WorkItemStatus.Done, Now.AddHours(3));

        item.MoveTo(WorkItemStatus.InProgress, Now.AddHours(4));

        Assert.Equal(WorkItemStatus.InProgress, item.Status);
        Assert.Null(item.CompletedAt);
    }

    [Fact]
    public void Update_ChangesFieldsAndTimestamp()
    {
        var item = NewItem();
        var later = Now.AddMinutes(5);

        item.Update("  Novo título  ", "Detalhe", WorkItemPriority.Critical, later);

        Assert.Equal("Novo título", item.Title);
        Assert.Equal("Detalhe", item.Description);
        Assert.Equal(WorkItemPriority.Critical, item.Priority);
        Assert.Equal(later, item.UpdatedAt);
    }

    [Fact]
    public void Update_WithInvalidTitle_KeepsPreviousValues()
    {
        var item = NewItem();

        Assert.Throws<DomainException>(() => item.Update("", "x", WorkItemPriority.High, Now.AddMinutes(5)));

        Assert.Equal("Implementar CRUD", item.Title);
        Assert.Equal(WorkItemPriority.Medium, item.Priority);
        Assert.Equal(Now, item.UpdatedAt);
    }
}
