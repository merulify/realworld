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

public class DraftDetailsHandlerTests : HandlerTestBase
{
    private readonly Mock<ICurrentUserAccessor> _currentUserAccessor;
    private readonly DraftDetails.QueryHandler _handler;

    public DraftDetailsHandlerTests()
    {
        _currentUserAccessor = new Mock<ICurrentUserAccessor>();
        _currentUserAccessor.Setup(x => x.GetCurrentUsername()).Returns("testuser");
        _handler = new DraftDetails.QueryHandler(Context, _currentUserAccessor.Object);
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
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        Context.Articles.Add(draft);
        await Context.SaveChangesAsync();
        return draft;
    }

    [Fact]
    public async Task Handle_ShouldReturnDraft_WhenOwnerRequests()
    {
        // Arrange
        await SeedDraftAsync();

        // Act
        var result = await _handler.Handle(new DraftDetails.Query("my-draft"), CancellationToken.None);

        // Assert
        result.Article.Slug.Should().Be("my-draft");
        result.Article.Title.Should().Be("My Draft");
    }

    [Fact]
    public async Task Handle_ShouldThrowForbidden_WhenNonOwnerRequests()
    {
        // Arrange
        await SeedDraftAsync("owner");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<RestException>(
            async () => await _handler.Handle(new DraftDetails.Query("my-draft"), CancellationToken.None)
        );
        ex.Code.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenDraftDoesNotExist()
    {
        // Act & Assert
        var ex = await Assert.ThrowsAsync<RestException>(
            async () => await _handler.Handle(new DraftDetails.Query("nonexistent"), CancellationToken.None)
        );
        ex.Code.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenArticleIsPublished()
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

        // Act & Assert - should NOT expose published articles through the draft endpoint
        var ex = await Assert.ThrowsAsync<RestException>(
            async () => await _handler.Handle(new DraftDetails.Query("published"), CancellationToken.None)
        );
        ex.Code.Should().Be(System.Net.HttpStatusCode.NotFound);
    }
}
