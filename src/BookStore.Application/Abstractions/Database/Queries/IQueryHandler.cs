using BookStore.Domain.Abstractions;

namespace BookStore.Application.Abstractions.Database.Queries;

public interface IQueryHandler<TEntity> where TEntity : IIdentifiable
{
    public Task HandleAsync(CancellationToken cancellationToken);
}
