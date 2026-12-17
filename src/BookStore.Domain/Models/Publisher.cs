using BookStore.Domain.Abstractions;

namespace BookStore.Domain.Models;

public sealed class Publisher : IIdentifiable
{
    public static class Constraints
    {
        public static class Name
        {
            public const int MinLength = 2;
            public const int MaxLength = 256;
        }

        public static class Address
        {
            public const int MaxLength = 128;
        }

        public static class Website
        {
            public const int MaxLength = 128;
        }
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Address { get; private set; } = default!;
    public string? Website { get; private set; } = default!;

    public ICollection<Book> Books { get; private set; } = new List<Book>();

    public Publisher() { }

    public Publisher(string name, string address, string? website)
    {
        Name = name;
        Address = address;
        Website = website;
    }

    public void UpdateName(string name)
    {
        if (name.Length < Constraints.Name.MinLength || name.Length > Constraints.Name.MaxLength)
        {
            throw new DomainException("Invalid name length");
        }

        Name = name;
    }

    public void UpdateAddress(string address)
    {
        if (address.Length > Constraints.Address.MaxLength)
        {
            throw new DomainException("Invalid address length");
        }

        Address = address;
    }

    public void UpdateWebsite(string website)
    {
        if (website.Length > Constraints.Website.MaxLength)
        {
            throw new DomainException("Invalid website length");
        }

        Website = website;
    }

    public void Update(Publisher publisher)
    {
        Name = publisher.Name;
        Address = publisher.Address;
        Website = publisher.Website;
    }
}
