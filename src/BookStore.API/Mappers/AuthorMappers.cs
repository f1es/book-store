using BookStore.Contracts.Rest.v1.Authors;
using BookStore.Domain.Models;

namespace BookStore.API.Mappers;

public static class AuthorMappers
{
    public static Author ToModel(this CreateAuthorRequest requestDto, DateOnly today)
    {
        return new Author(
            requestDto.FirstName,
            requestDto.LastName,
            requestDto.Biography,
            requestDto.Birthday,
            today,
            requestDto.Nationality);
    }

    public static AuthorResponse ToResponse(this Author author)
    {
        return new AuthorResponse(
            author.Id,
            author.FirstName,
            author.LastName,
            author.Biography,
            author.Birthday,
            author.Nationality
        );
    }
}
