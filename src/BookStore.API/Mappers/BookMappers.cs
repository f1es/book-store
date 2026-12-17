using BookStore.Contracts.Rest.v1.Books;
using BookStore.Domain.Models;

namespace BookStore.API.Mappers;

public static class BookMappers
{
    public static Book ToModel(this CreateBookRequest bookRequestDto, DateOnly today)
    {
        return new Book(
            bookRequestDto.Title,
            bookRequestDto.Description,
            bookRequestDto.PublicationDate,
            today,
            bookRequestDto.Price,
            bookRequestDto.Pages,
            bookRequestDto.WeightKg,
            bookRequestDto.AuthorId,
            bookRequestDto.PublisherId);
    }

    public static BookResponse ToResponse(this Book book)
    {
        return new BookResponse(
            book.Id,
            book.Title,
            book.Description,
            book.PublicationDate,
            book.Price,
            book.AuthorId,
            book.PublisherId);
    }
        
}
