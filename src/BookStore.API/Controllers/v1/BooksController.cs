using BookStore.API.Extensions;
using BookStore.API.Mappers;
using BookStore.Application.Abstractions.Database.Models;
using BookStore.Application.Extensions;
using BookStore.Contracts.Applications.Services;
using BookStore.Contracts.Rest.v1.Books;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers.v1;

[ApiController]
[Route("api/v1/books")]
public sealed class BooksController : ControllerBase
{
    private readonly IBooksService _booksService;
    private readonly TimeProvider _timeProvider;

    public BooksController(IBooksService booksService, TimeProvider timeProvider)
    {
        _booksService = booksService;
        _timeProvider = timeProvider;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBook([FromRoute] int id, CancellationToken ct)
    {
        var result = await _booksService.GetAsync(id, ct);

        return result.ToActionResult(b => b.ToResponse());
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedCollection<BookResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBooks([FromQuery] PaginationParameters pagination, CancellationToken ct)
    {
        var books = await _booksService.GetCollectionAsync(pagination, ct);

        return Ok(books.MapTo(b => b.ToResponse()));
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBook([FromBody] CreateBookRequest requestDto, CancellationToken ct)
    {
        var book = requestDto.ToModel(_timeProvider.GetUtcNow().ToDateOnly());

        var result = await _booksService.CreateAsync(book, ct);

        return result.ToActionResult(b => b.ToResponse());
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBook([FromRoute] int id, CancellationToken ct)
    {
        var result = await _booksService.DeleteAsync(id, ct);

        return result.ToActionResult();
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBook([FromRoute] int id, [FromBody] CreateBookRequest requestDto, CancellationToken ct)
    {
        var book = requestDto.ToModel(_timeProvider.GetUtcNow().ToDateOnly());

        var result = await _booksService.UpdateAsync(id, book, ct);

        return result.ToActionResult();
    }
}
