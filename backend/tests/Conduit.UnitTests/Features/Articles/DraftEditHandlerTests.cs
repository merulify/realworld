using System;
using System.Threading;
using System.Threading.Tasks;
using Conduit.Domain;
using Conduit.Features.Articles;
using Conduit.Infrastructure;
using Conduit.Infrastructure.Errors;
using FluentAssertions;
using Moq;
using Xunit;

namespace Conduit.UnitTests.Features.Articles;

public class DraftEditHandlerTests : HandlerTestBase
{
    private readonly Mock<ICurrentUserAccessor> _currentUserAccessor;
    private readonly DraftEdit.Handler _handler;

    public DraftEditHandlerTests()
    {
        _currentUserAccessor = new Mock<ICurrentUserAccessor>();
        _currentUserAccessor.Setup(x => x.GetCurrentUsername()).Returns("testuser");
        _handler = new DraftEdit.Handler(Context, _currentUserAccessor.Object);
    }

    private async Task<(Person author, Article draft)> SeedDraftAsync(string username = "testuser")
    {
        var author = new Person { Username = username, Email = $"{username}@example.com" };
        Context.Persons.Add(author);

        var draft = new Article
        {
            Title = "Original Draft",
            Slug = "original-draft",
            Description = "Original Desc",
            Body = "Original Body",
            Author = author,
            IsDraft = true,
            CreatedAt = DateTime.UtcNow.AddHours(-1),
            UpdatedAt = DateTime.UtcNow.AddHours(-1),
        };
        Context.Articles.Add(draft);
        await Context.SaveChangesAsync();
        return (author, draft);
    }

    [Fact]
    public async Task Handle_ShouldUpdateDraft_WhenOwnerEdits()
    {
        // Arrange
        await SeedDraftAsync();

        var command = new DraftEdit.Command(
            new Create.ArticleData
            {
                Title = "Updated Draft",
                Description = "Updated Desc",
                Body = "Updated Body",
            },
            "original-draft"
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Article.Title.Should().Be("Updated Draft");
        result.Article.Slug.Should().Be("updated-draft");
    }

    [Fact]
    public async Task Handle_ShouldSetUpdatedAt_OnDraftUpdate()
    {
        // Arrange
        var (_, draft) = await SeedDraftAsync();
        var oldUpdatedAt = draft.UpdatedAt;

        var command = new DraftEdit.Command(
            new Create.ArticleData
            {
                Title = "New Title",
                Description = "New Desc",
                Body = "New Body",
            },
            "original-draft"
        );

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        var updated = await Context.Articles.FindAsync(draft.ArticleId);
        updated!.UpdatedAt.Should().BeOnOrAfter(oldUpdatedAt);
    }

    [Fact]
    public async Task Handle_ShouldThrowForbidden_WhenNonOwnerEdits()
    {
        // Arrange
        await SeedDraftAsync("owner");

        // currentUser is "testuser", not "owner"
        var command = new DraftEdit.Command(
            new Create.ArticleData
            {
                Title = "Hijacked",
                Description = "Desc",
                Body = "Body",
            },
            "original-draft"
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
        var command = new DraftEdit.Command(
            new Create.ArticleData
            {
                Title = "Title",
                Description = "Desc",
                Body = "Body",
            },
            "nonexistent-draft"
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<RestException>(
            async () => await _handler.Handle(command, CancellationToken.None)
        );
        ex.Code.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenArticleIsPublishedNotDraft()
    {
        // Arrange
        var author = new Person { Username = "testuser", Email = "test@example.com" };
        Context.Persons.Add(author);

        var published = new Article
        {
            Title = "Published",
            Slug = "published",
            Description = "Desc",
            Body = "Body",
            Author = author,
            IsDraft = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        Context.Articles.Add(published);
        await Context.SaveChangesAsync();

        var command = new DraftEdit.Command(
            new Create.ArticleData
            {
                Title = "Title",
                Description = "Desc",
                Body = "Body",
            },
            "published"
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<RestException>(
            async () => await _handler.Handle(command, CancellationToken.None)
        );
        ex.Code.Should().Be(System.Net.HttpStatusCode.NotFound);
    }
}
