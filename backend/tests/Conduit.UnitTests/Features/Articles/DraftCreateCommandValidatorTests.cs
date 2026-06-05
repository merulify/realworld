using Conduit.Features.Articles;
using FluentValidation.TestHelper;
using Xunit;

namespace Conduit.UnitTests.Features.Articles;

public class DraftCreateCommandValidatorTests
{
    private readonly DraftCreate.CommandValidator _validator;

    public DraftCreateCommandValidatorTests()
    {
        _validator = new DraftCreate.CommandValidator();
    }

    [Fact]
    public void Should_HaveError_When_ArticleIsNull()
    {
        var command = new DraftCreate.Command(null!);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Article);
    }

    [Fact]
    public void Should_HaveError_When_TitleIsEmpty()
    {
        var command = new DraftCreate.Command(
            new Create.ArticleData { Title = "", Description = "Desc", Body = "Body" }
        );
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Article.Title");
    }

    [Fact]
    public void Should_HaveError_When_DescriptionIsEmpty()
    {
        var command = new DraftCreate.Command(
            new Create.ArticleData { Title = "Title", Description = "", Body = "Body" }
        );
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Article.Description");
    }

    [Fact]
    public void Should_HaveError_When_BodyIsEmpty()
    {
        var command = new DraftCreate.Command(
            new Create.ArticleData { Title = "Title", Description = "Desc", Body = "" }
        );
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Article.Body");
    }

    [Fact]
    public void Should_NotHaveError_When_AllRequiredFieldsPresent()
    {
        var command = new DraftCreate.Command(
            new Create.ArticleData
            {
                Title = "Valid Title",
                Description = "Valid Description",
                Body = "Valid Body",
            }
        );
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
