using BookStore.Contracts.Rest.v1.Publishers;
using BookStore.Domain.Models;

namespace BookStore.API.Mappers;

public static class PublisherMappers
{
    public static Publisher ToModel(this CreatePublisherRequest requestDto)
    {
        return new Publisher(
            requestDto.Name,
            requestDto.Address,
            requestDto.Website);
    }

    public static PublisherResponse ToResponse(this Publisher publisher)
    {
        return new PublisherResponse(
            publisher.Id,
            publisher.Name,
            publisher.Address,
            publisher.Website);
    }
}
