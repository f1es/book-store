using BookStore.Domain.Abstractions;

namespace BookStore.Domain.Models;

public sealed class Book : IIdentifiable
{
    public static class Constraints
    {
        public static class Title
        {
            public const int MinLength = 1;
            public const int MaxLength = 300;
        }

        public static class Description
        {
            public const int MaxLength = 3000;
        }

        public static class PublicationDate
        {
            public static readonly DateOnly Min = new DateOnly(1500, 01, 01);
        }

        public static class Price
        {
            public const decimal MinDollarPrice = 1.2M;
            public const decimal MaxDollarPrice = 1000.0M;
        }

        public static class PagesCount
        {
            public const int Min = 1;
            public const int Max = 3000;
        }

        public static class Weight
        {
            public const double MinKg = 0.08;
            public const double MaxKg = 10;
        }
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; } = default!;

    public DateOnly PublicationDate { get; private set; }
    public decimal Price { get; private set; }
    public int Pages { get; private set; }
    public double WeightKg { get; private set; }

    public int AuthorId { get; private set; }
    public int PublisherId { get; private set; }

    public Author Author { get; private set; } = default!;
    public Publisher Publisher { get; private set; } = default!;

    private Book() { }

    public Book(
        string title,
        string? description,
        DateOnly publicationDate,
        DateOnly today,
        decimal price,
        int pages,
        double weightKg,
        int authorId,
        int publisherId)
    {
        UpdateTitle(title);
        UpdateDescription(description);
        UpdatePublicationDate(publicationDate, today);
        UpdatePrice(price);
        UpdatePagesCount(pages);
        UpdateWeight(weightKg);
        
        AuthorId = authorId;
        PublisherId = publisherId;
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Book must have a title");
        }

        if (title.Length < Constraints.Title.MinLength || title.Length > Constraints.Title.MaxLength)
        {
            throw new DomainException("Invalid title length");
        }

        Title = title;
    }

    public void UpdateDescription(string? description)
    {
        if (description?.Length > Constraints.Description.MaxLength)
        {
            throw new DomainException("Invalid description length");
        }

        Description = description;
    }

    public void UpdatePublicationDate(DateOnly publicationDate, DateOnly today)
    {
        if (publicationDate < Constraints.PublicationDate.Min || publicationDate > today)
        {
            throw new DomainException("Invalid publication date");
        }

        PublicationDate = publicationDate;
    }

    public void UpdatePrice(decimal price)
    {
        if (price < Constraints.Price.MinDollarPrice || price > Constraints.Price.MaxDollarPrice)
        {
            throw new DomainException("Price can't be less that 1.2$ or more that 1k$");
        }

        Price = price;
    }

    public void UpdatePagesCount(int count)
    {
        if (count <= Constraints.PagesCount.Min || count > Constraints.PagesCount.Max)
        {
            throw new DomainException("Invalid pages count");
        }

        Pages = count;
    }

    public void UpdateWeight(double weightKg)
    {
        if (weightKg <= Constraints.Weight.MinKg || weightKg > Constraints.Weight.MaxKg)
        {
            throw new DomainException("Invalid weight");
        }

        WeightKg = weightKg;
    }

    public void Update(Book book, DateOnly today)
    {
        UpdateTitle(book.Title);
        UpdateDescription(book.Description);
        UpdatePublicationDate(book.PublicationDate, today);
        UpdatePrice(book.Price);
        UpdatePagesCount(book.Pages);
        UpdateWeight(book.WeightKg);

        AuthorId = book.AuthorId;
        PublisherId = book.PublisherId;
    }
}
