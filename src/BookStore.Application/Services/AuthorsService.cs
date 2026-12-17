using BookStore.Application.Abstractions.Database.Models;
using BookStore.Application.Abstractions.Database.Repositories;
using BookStore.Application.Extensions;
using BookStore.Application.Results;
using BookStore.Contracts.Applications.Services;
using BookStore.Contracts.Infrastructure.Database;
using BookStore.Domain.Models;

namespace BookStore.Application.Services;

public class AuthorsService : IAuthorsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBulkRepository<Author> _bulkRepository;
    private readonly TimeProvider _timeProvider;

    public AuthorsService(
        IUnitOfWork unitOfWork, 
        IBulkRepository<Author> bulkRepository,
        TimeProvider timeProvider)
    {
        _unitOfWork = unitOfWork;
        _bulkRepository = bulkRepository;
        _timeProvider = timeProvider;
    }

    public async Task<ServiceResult<Author>> CreateAsync(Author author, CancellationToken ct = default)
    {
        _unitOfWork.AuthorRepository.Add(author);
        await _unitOfWork.SaveChangesAsync(ct);

        return author;
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var affectedRows = await _bulkRepository.BulkDeleteAsync(a => a.Id == id, ct: ct);

        return affectedRows == 0
            ? ServiceResult.NotFound("Author not found")
            : ServiceResult.Success();
    }

    public async Task<ServiceResult<Author>> GetAsync(int id, CancellationToken ct = default)
    {
        var author = await _unitOfWork.AuthorRepository.GetByIdAsync(id, ct: ct);

        return author is null
            ? ServiceResult<Author>.NotFound("Author not found")
            : author;
    }

    public async Task<PagedCollection<Author>> GetCollectionAsync(PaginationParameters paginationParameters, CancellationToken ct = default)
    {
        return await _unitOfWork.AuthorRepository.GetPagedCollectionAsync(paginationParameters, ct: ct);
    }

    public async Task<ServiceResult> UpdateAsync(int id, Author author, CancellationToken ct = default)
    {
        var existingAuthor = await _unitOfWork.AuthorRepository.GetByIdAsync(id, trackChanges: true, ct: ct);
        if (existingAuthor is null)
        {
            return ServiceResult.NotFound("Author not found");
        }

        existingAuthor.Update(author, _timeProvider.GetUtcNow().ToDateOnly());
        await _unitOfWork.SaveChangesAsync(ct);

        return ServiceResult.Success();
    }
}
