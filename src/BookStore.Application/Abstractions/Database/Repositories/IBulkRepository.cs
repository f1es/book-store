using BookStore.Domain.Abstractions;
using System.Linq.Expressions;

namespace BookStore.Application.Abstractions.Database.Repositories;

public interface IBulkRepository<TEntity> where TEntity : class, IIdentifiable
{
    Task<int> BulkDeleteAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default);
}
