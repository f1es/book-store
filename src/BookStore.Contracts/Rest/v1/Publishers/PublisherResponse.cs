namespace BookStore.Contracts.Rest.v1.Publishers;

public record PublisherResponse(
    int Id,
    string Name,
    string Address,
    string? Website);
