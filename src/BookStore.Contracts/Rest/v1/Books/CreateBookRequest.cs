namespace BookStore.Contracts.Rest.v1.Books;

public record CreateBookRequest(
    string Title,
    string? Description,
    DateOnly PublicationDate,
    decimal Price,
    int Pages,
    double WeightKg,
    int AuthorId,
    int PublisherId);
