namespace BookStore.Contracts.Rest.v1.Publishers;

public record CreatePublisherRequest(
    string Name,
    string Address,
    string? Website);
