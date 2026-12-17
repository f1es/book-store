using BookStore.Domain.Abstractions;

namespace BookStore.Application.Abstractions.Database.Queries;

public interface IQuery<TResult> where TResult : IIdentifiable
{
    
}
