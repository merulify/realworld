using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Conduit.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Conduit.Features.Articles;

public class DraftList
{
    public record Query(int? Limit, int? Offset) : IRequest<ArticlesEnvelope>;

    public class QueryHandler(ConduitContext context, ICurrentUserAccessor currentUserAccessor)
        : IRequestHandler<Query, ArticlesEnvelope>
    {
        public async Task<ArticlesEnvelope> Handle(
            Query message,
            CancellationToken cancellationToken
        )
        {
            var currentUsername = currentUserAccessor.GetCurrentUsername();

            var queryable = context
                .Articles.GetAllData()
                .AsTracking()
                .Where(x => x.IsDraft && x.Author!.Username == currentUsername);

            var totalCount = queryable.Count();

            var articles = await queryable
                .OrderByDescending(x => x.UpdatedAt)
                .Skip(message.Offset ?? 0)
                .Take(message.Limit ?? 20)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return new ArticlesEnvelope { Articles = articles, ArticlesCount = totalCount };
        }
    }
}
