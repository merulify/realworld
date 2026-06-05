using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Conduit.Domain;
using Conduit.Infrastructure;
using Conduit.Infrastructure.Errors;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Conduit.Features.Articles;

public class DraftPublish
{
    public record Command(Create.ArticleData Article, string Slug) : IRequest<ArticleEnvelope>;

    public class CommandValidator : AbstractValidator<Command>
    {
        public CommandValidator() =>
            RuleFor(x => x.Article).NotNull().SetValidator(new Create.ArticleDataValidator());
    }

    public class Handler(ConduitContext context, ICurrentUserAccessor currentUserAccessor)
        : IRequestHandler<Command, ArticleEnvelope>
    {
        public async Task<ArticleEnvelope> Handle(
            Command message,
            CancellationToken cancellationToken
        )
        {
            var article = await context
                .Articles.Include(x => x.ArticleTags)
                .Include(x => x.Author)
                .Where(x => x.Slug == message.Slug && x.IsDraft)
                .FirstOrDefaultAsync(cancellationToken);

            if (article == null)
            {
                throw new RestException(
                    HttpStatusCode.NotFound,
                    new { Article = Constants.NOT_FOUND }
                );
            }

            if (article.Author?.Username != currentUserAccessor.GetCurrentUsername())
            {
                throw new RestException(
                    HttpStatusCode.Forbidden,
                    new { Article = "Forbidden" }
                );
            }

            article.Title = message.Article.Title ?? article.Title;
            article.Description = message.Article.Description ?? article.Description;
            article.Body = message.Article.Body ?? article.Body;
            article.Slug = article.Title.GenerateSlug();

            var articleTagList = message.Article.TagList ?? Enumerable.Empty<string>();
            var articleTagsToCreate = GetArticleTagsToCreate(article, articleTagList);
            var articleTagsToDelete = GetArticleTagsToDelete(article, articleTagList);

            context.Tags.AttachRange(
                [.. articleTagsToCreate.Where(x => x.Tag is not null).Select(a => a.Tag!)]
            );
            await context.ArticleTags.AddRangeAsync(articleTagsToCreate, cancellationToken);
            context.ArticleTags.RemoveRange(articleTagsToDelete);

            var publishedAt = DateTime.UtcNow;
            article.IsDraft = false;
            article.CreatedAt = publishedAt;
            article.UpdatedAt = publishedAt;

            await context.SaveChangesAsync(cancellationToken);

            article = await context
                .Articles.GetAllData()
                .FirstOrDefaultAsync(x => x.ArticleId == article.ArticleId, cancellationToken);

            if (article is null)
            {
                throw new RestException(
                    HttpStatusCode.NotFound,
                    new { Article = Constants.NOT_FOUND }
                );
            }

            return new ArticleEnvelope(article);
        }

        private static List<ArticleTag> GetArticleTagsToCreate(
            Article article,
            IEnumerable<string> articleTagList
        )
        {
            var articleTagsToCreate = new List<ArticleTag>();
            foreach (var tag in articleTagList)
            {
                var at = article.ArticleTags?.FirstOrDefault(t => t.TagId == tag);
                if (at == null)
                {
                    at = new ArticleTag
                    {
                        Article = article,
                        ArticleId = article.ArticleId,
                        Tag = new Tag { TagId = tag },
                        TagId = tag,
                    };
                    articleTagsToCreate.Add(at);
                }
            }
            return articleTagsToCreate;
        }

        private static List<ArticleTag> GetArticleTagsToDelete(
            Article article,
            IEnumerable<string> articleTagList
        )
        {
            var articleTagsToDelete = new List<ArticleTag>();
            foreach (var tag in article.ArticleTags)
            {
                var at = articleTagList.FirstOrDefault(t => t == tag.TagId);
                if (at == null)
                {
                    articleTagsToDelete.Add(tag);
                }
            }
            return articleTagsToDelete;
        }
    }
}
