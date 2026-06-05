using System;
using System.Threading;
using System.Threading.Tasks;
using Conduit.Domain;
using Conduit.Features.Articles;
using Conduit.Infrastructure;
using FluentAssertions;
using Moq;
using Xunit;

namespace Conduit.UnitTests.Features.Articles;

public class DraftListHandlerTests : HandlerTestBase
{
    private readonly Mock<ICurrentUserAccessor> _currentUserAccessor;
    private readonly DraftList.QueryHandler _handler;

    public DraftListHandlerTests()
    {
        _currentUserAccessor = new Mock<ICurrentUserAccessor>();
        _currentUserAccessor.Setup(x => x.GetCurrentUsername()).Returns("testuser");
        _handler = new DraftList.QueryHandler(Context, _currentUserAccessor.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnOnlyOwnerDrafts()
    {
        // Arrange
        var owner = new Person { Username = "testuser", Email = "testuser@example.com" };
        var other = new Person { Username = "other", Email = "other@example.com" };
        Context.Persons.AddRange(owner, other);

        var myDraft = new Article
        {
            Title = "My Draft",
            Slug = "my-draft",
            Description = "Desc",
            Body = "Body",
            Author = owner,
            IsDraft = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var otherDraft = new Article
        {
            Title = "Other Draft",
            Slug = "other-draft",
            Description = "Desc",
            Body = "Body",
            Author = other,
            IsDraft = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        Context.Articles.AddRange(myDraft, otherDraft);
        await Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new DraftList.Query(null, null), CancellationToken.None);

        // Assert
        result.Articles.Should().HaveCount(1);
        result.Articles[0].Slug.Should().Be("my-draft");
    }

    [Fact]
    public async Task Handle_ShouldExcludePublishedArticles()
    {
        // Arrange
        var owner = new Person { Username = "testuser", Email = "testuser@example.com" };
        Context.Persons.Add(owner);

        var draft = new Article
        {
            Title = "Draft",
            Slug = "draft",
            Description = "Desc",
            Body = "Body",
            Author = owner,
            IsDraft = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var published = new Article
        {
            Title = "Published",
            Slug = "published",
            Description = "Desc",
            Body = "Body",
            Author = owner,
            IsDraft = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        Context.Articles.AddRange(draft, published);
        await Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new DraftList.Query(null, null), CancellationToken.None);

        // Assert
        result.Articles.Should().HaveCount(1);
        result.Articles[0].Slug.Should().Be("draft");
    }

    [Fact]
    public async Task Handle_ShouldOrderByUpdatedAtDescending()
    {
        // Arrange
        var owner = new Person { Username = "testuser", Email = "testuser@example.com" };
        Context.Persons.Add(owner);

        var older = new Article
        {
            Title = "Older Draft",
            Slug = "older-draft",
            Description = "Desc",
            Body = "Body",
            Author = owner,
            IsDraft = true,
            CreatedAt = DateTime.UtcNow.AddHours(-2),
            UpdatedAt = DateTime.UtcNow.AddHours(-2),
        };

        var newer = new Article
        {
            Title = "Newer Draft",
            Slug = "newer-draft",
            Description = "Desc",
            Body = "Body",
            Author = owner,
            IsDraft = true,
            CreatedAt = DateTime.UtcNow.AddHours(-1),
            UpdatedAt = DateTime.UtcNow.AddHours(-1),
        };

        Context.Articles.AddRange(older, newer);
        await Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new DraftList.Query(null, null), CancellationToken.None);

        // Assert
        result.Articles[0].Slug.Should().Be("newer-draft");
        result.Articles[1].Slug.Should().Be("older-draft");
    }

    [Fact]
    public async Task Handle_ShouldReturnEmpty_WhenUserHasNoDrafts()
    {
        // Arrange
        var owner = new Person { Username = "testuser", Email = "testuser@example.com" };
        Context.Persons.Add(owner);
        await Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new DraftList.Query(null, null), CancellationToken.None);

        // Assert
        result.Articles.Should().BeEmpty();
        result.ArticlesCount.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldApplyPagination()
    {
        // Arrange
        var owner = new Person { Username = "testuser", Email = "testuser@example.com" };
        Context.Persons.Add(owner);

        for (var i = 0; i < 5; i++)
        {
            Context.Articles.Add(
                new Article
                {
                    Title = $"Draft {i}",
                    Slug = $"draft-{i}",
                    Description = "Desc",
                    Body = "Body",
                    Author = owner,
                    IsDraft = true,
                    CreatedAt = DateTime.UtcNow.AddHours(-i),
                    UpdatedAt = DateTime.UtcNow.AddHours(-i),
                }
            );
        }
        await Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(
            new DraftList.Query(Limit: 2, Offset: 1),
            CancellationToken.None
        );

        // Assert
        result.Articles.Should().HaveCount(2);
        result.ArticlesCount.Should().Be(5);
    }
}
