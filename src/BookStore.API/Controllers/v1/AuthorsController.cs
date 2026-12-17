using BookStore.API.Extensions;
using BookStore.API.Mappers;
using BookStore.Application.Abstractions.Database.Models;
using BookStore.Application.Extensions;
using BookStore.Contracts.Applications.Services;
using BookStore.Contracts.Rest.v1.Authors;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers.v1;

[ApiController]
[Route("api/v1/authors")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public sealed class AuthorsController : ControllerBase
{
    private readonly TimeProvider _timeProvider;
    private readonly IAuthorsService _authorsService;

    public AuthorsController(IAuthorsService authorsService, TimeProvider timeProvider)
    {
        _authorsService = authorsService;
        _timeProvider = timeProvider;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthorResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAuthor([FromRoute] int id, CancellationToken ct)
    {
        var result = await _authorsService.GetAsync(id, ct);

        return result.ToActionResult(a => a.ToResponse());
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedCollection<AuthorResponse>))]
    public async Task<IActionResult> GetAuthors([FromQuery] PaginationParameters pagination, CancellationToken ct)
    {
        var authors = await _authorsService.GetCollectionAsync(pagination, ct);

        return Ok(authors.MapTo(a => a.ToResponse()));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthorResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorRequest requestDto, CancellationToken ct)
    {
        var author = requestDto.ToModel(_timeProvider.GetUtcNow().ToDateOnly());

        var result = await _authorsService.CreateAsync(author, ct);

        return result.ToActionResult(a => a.ToResponse());
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAuthor([FromRoute] int id, CancellationToken ct)
    {
        var result = await _authorsService.DeleteAsync(id, ct);

        return result.ToActionResult();
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAuthor([FromRoute] int id, [FromBody] CreateAuthorRequest requestDto, CancellationToken ct)
    {
        var author = requestDto.ToModel(_timeProvider.GetUtcNow().ToDateOnly());

        var result = await _authorsService.UpdateAsync(id, author, ct);

        return result.ToActionResult();
    }
}
