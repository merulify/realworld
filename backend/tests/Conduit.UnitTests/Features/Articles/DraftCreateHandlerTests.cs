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

public class DraftCreateHandlerTests : HandlerTestBase
{
    private readonly Mock<ICurrentUserAccessor> _currentUserAccessor;
    private readonly DraftCreate.Handler _handler;

    public DraftCreateHandlerTests()
    {
        _currentUserAccessor = new Mock<ICurrentUserAccessor>();
        _handler = new DraftCreate.Handler(Context, _currentUserAccessor.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateDraft_WhenValidDataProvided()
    {
        // Arrange
        var author = new Person { Username = "testuser", Email = "test@example.com" };
        Context.Persons.Add(author);
        await Context.SaveChangesAsync();

        _currentUserAccessor.Setup(x => x.GetCurrentUsername()).Returns("testuser");

        var command = new DraftCreate.Command(
            new Create.ArticleData
            {
                Title = "My Draft",
                Description = "Draft description",
                Body = "Draft body",
                TagList = ["draft", "test"],
            }
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Article.Title.Should().Be("My Draft");
        result.Article.Slug.Should().Be("my-draft");
    }

    [Fact]
    public async Task Handle_ShouldSetIsDraft_ToTrue()
    {
        // Arrange
        var author = new Person { Username = "testuser", Email = "test@example.com" };
        Context.Persons.Add(author);
        await Context.SaveChangesAsync();

        _currentUserAccessor.Setup(x => x.GetCurrentUsername()).Returns("testuser");

        var command = new DraftCreate.Command(
            new Create.ArticleData
            {
                Title = "Draft",
                Description = "Desc",
                Body = "Body",
            }
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var savedArticle = await Context.Articles.FindAsync(result.Article.ArticleId);
        savedArticle!.IsDraft.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldNotExposeNewDraft_InPublicList()
    {
        // Arrange
        var author = new Person { Username = "testuser", Email = "test@example.com" };
        Context.Persons.Add(author);
        await Context.SaveChangesAsync();

        _currentUserAccessor.Setup(x => x.GetCurrentUsername()).Returns("testuser");

        var command = new DraftCreate.Command(
            new Create.ArticleData
            {
                Title = "Private Draft",
                Description = "Desc",
                Body = "Body",
            }
        );

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert - draft must not appear in public article list
        var publicArticles = await Context.Articles.Where(a => !a.IsDraft).ToListAsync();
        publicArticles.Should().BeEmpty();
    }
}
