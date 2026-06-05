using System.Threading;
using System.Threading.Tasks;
using Conduit.Infrastructure.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Conduit.Features.Articles;

[Route("articles")]
public class ArticlesController(IMediator mediator) : Controller
{
    [HttpGet]
    public Task<ArticlesEnvelope> Get(
        [FromQuery] string? tag,
        [FromQuery] string? author,
        [FromQuery] string? favorited,
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    ) => mediator.Send(new List.Query(tag, author, favorited, limit, offset), cancellationToken);

    [HttpGet("feed")]
    public Task<ArticlesEnvelope> GetFeed(
        [FromQuery] string? tag,
        [FromQuery] string? author,
        [FromQuery] string? favorited,
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    ) =>
        mediator.Send(
            new List.Query(tag, author, favorited, limit, offset) { IsFeed = true },
            cancellationToken
        );

    [HttpGet("{slug}")]
    public Task<ArticleEnvelope> Get(string slug, CancellationToken cancellationToken) =>
        mediator.Send(new Details.Query(slug), cancellationToken);

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtIssuerOptions.Schemes)]
    public Task<ArticleEnvelope> Create(
        [FromBody] Create.Command command,
        CancellationToken cancellationToken
    ) => mediator.Send(command, cancellationToken);

    [HttpPut("{slug}")]
    [Authorize(AuthenticationSchemes = JwtIssuerOptions.Schemes)]
    public Task<ArticleEnvelope> Edit(
        string slug,
        [FromBody] Edit.Model model,
        CancellationToken cancellationToken
    ) => mediator.Send(new Edit.Command(model, slug), cancellationToken);

    [HttpDelete("{slug}")]
    [Authorize(AuthenticationSchemes = JwtIssuerOptions.Schemes)]
    public Task Delete(string slug, CancellationToken cancellationToken) =>
        mediator.Send(new Delete.Command(slug), cancellationToken);

    [HttpPost("drafts")]
    [Authorize(AuthenticationSchemes = JwtIssuerOptions.Schemes)]
    public Task<ArticleEnvelope> CreateDraft(
        [FromBody] DraftCreate.Command command,
        CancellationToken cancellationToken
    ) => mediator.Send(command, cancellationToken);

    [HttpGet("drafts")]
    [Authorize(AuthenticationSchemes = JwtIssuerOptions.Schemes)]
    public Task<ArticlesEnvelope> GetDrafts(
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    ) => mediator.Send(new DraftList.Query(limit, offset), cancellationToken);

    [HttpGet("drafts/{slug}")]
    [Authorize(AuthenticationSchemes = JwtIssuerOptions.Schemes)]
    public Task<ArticleEnvelope> GetDraft(string slug, CancellationToken cancellationToken) =>
        mediator.Send(new DraftDetails.Query(slug), cancellationToken);

    [HttpPut("drafts/{slug}")]
    [Authorize(AuthenticationSchemes = JwtIssuerOptions.Schemes)]
    public Task<ArticleEnvelope> EditDraft(
        string slug,
        [FromBody] DraftEditBody body,
        CancellationToken cancellationToken
    ) => mediator.Send(new DraftEdit.Command(body.Article, slug), cancellationToken);

    [HttpPost("drafts/{slug}/publish")]
    [Authorize(AuthenticationSchemes = JwtIssuerOptions.Schemes)]
    public Task<ArticleEnvelope> PublishDraft(
        string slug,
        [FromBody] DraftPublishBody body,
        CancellationToken cancellationToken
    ) => mediator.Send(new DraftPublish.Command(body.Article, slug), cancellationToken);
}

public record DraftEditBody(Create.ArticleData Article);
public record DraftPublishBody(Create.ArticleData Article);
