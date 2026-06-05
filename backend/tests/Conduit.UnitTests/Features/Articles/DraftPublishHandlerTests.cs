using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Conduit.Domain;
using Conduit.Features.Articles;
using Conduit.Infrastructure;
using Conduit.Infrastructure.Errors;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Conduit.UnitTests.Features.Articles;

public class DraftPublishHandlerTests : HandlerTestBase
{
    private readonly Mock<ICurrentUserAccessor> _currentUserAccessor;
    private readonly DraftPublish.Handler _handler;

    public DraftPublishHandlerTests()
    {
        _currentUserAccessor = new Mock<ICurrentUserAccessor>();
        _currentUserAccessor.Setup(x => x.GetCurrentUsername()).Returns("testuser");
        _handler = new DraftPublish.Handler(Context, _currentUserAccessor.Object);
    }

    private async Task<Article> SeedDraftAsync(string authorUsername = "testuser")
    {
        var author = new Person { Username = authorUsername, Email = $"{authorUsername}@example.com" };
        Context.Persons.Add(author);

        var draft = new Article
        {
            Title = "My Draft",
            Slug = "my-draft",
            Description = "Draft Desc",
            Body = "Draft Body",
            Author = author,
            IsDraft = true,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow.AddDays(-1),
        };
        Context.Articles.Add(draft);
        await Context.SaveChangesAsync();
        return draft;
    }

    [Fact]
    public async Task Handle_ShouldPublishDraft_TransitioningIsDraftToFalse()
    {
        // Arrange
        var draft = await SeedDraftAsync();

        var command = new DraftPublish.Command(
            new Create.ArticleData
            {
                Title = "Published Title",
                Description = "Published Desc",
                Body = "Published Body",
            },
            "my-draft"
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Article.Title.Should().Be("Published Title");

        var savedArticle = await Context.Articles.FindAsync(draft.ArticleId);
        savedArticle!.IsDraft.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldResetTimestamps_OnPublish()
    {
        // Arrange
        var draft = await SeedDraftAsync();
        var oldCreatedAt = draft.CreatedAt;

        var command = new DraftPublish.Command(
            new Create.ArticleData
            {
                Title = "My Draft",
                Description = "Draft Desc",
                Body = "Draft Body",
            },
            "my-draft"
        );

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert — publication timestamps must be fresh
        var published = await Context.Articles.FindAsync(draft.ArticleId);
        published!.CreatedAt.Should().BeOnOrAfter(oldCreatedAt);
        published.UpdatedAt.Should().BeCloseTo(published.CreatedAt, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_ShouldThrowForbidden_WhenNonOwnerPublishes()
    {
        // Arrange
        await SeedDraftAsync("owner");

        var command = new DraftPublish.Command(
            new Create.ArticleData
            {
                Title = "Title",
                Description = "Desc",
                Body = "Body",
            },
            "my-draft"
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<RestException>(
            async () => await _handler.Handle(command, CancellationToken.None)
        );
        ex.Code.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenDraftDoesNotExist()
    {
        // Arrange
        var command = new DraftPublish.Command(
            new Create.ArticleData
            {
                Title = "Title",
                Description = "Desc",
                Body = "Body",
            },
            "nonexistent"
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<RestException>(
            async () => await _handler.Handle(command, CancellationToken.None)
        );
        ex.Code.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Handle_ShouldRemoveDraftFromDraftList_AfterPublishing()
    {
        // Arrange
        await SeedDraftAsync();

        var command = new DraftPublish.Command(
            new Create.ArticleData
            {
                Title = "Published",
                Description = "Desc",
                Body = "Body",
            },
            "my-draft"
        );

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert — should not appear in draft list anymore
        var drafts = await Context.Articles.Where(a => a.IsDraft).ToListAsync();
        drafts.Should().BeEmpty();
    }
}
