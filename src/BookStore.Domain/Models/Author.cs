using BookStore.Domain.Abstractions;

namespace BookStore.Domain.Models;

public sealed class Author : IIdentifiable
{
    public static class Constraints
    {
        public static class FirstName
        {
            public const int MinLength = 2;
            public const int MaxLength = 128;
        }

        public static class LastName
        {
            public const int MinLength = 2;
            public const int MaxLength = 128;
        }

        public static class Biography
        {
            public const int MaxLength = 512;
        }

        public static class Birthday
        {
            public readonly static DateOnly MinDate = new DateOnly(1500, 1, 1);
            public readonly static int MinAge = 16;
        }

        public static class Nationality
        {
            public const int MaxLength = 128;
        }
    }

    public int Id { get; private set; }
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string? Biography { get; private set; } = default!;
    public DateOnly Birthday { get; private set; }
    public string? Nationality { get; private set; }

    public ICollection<Book> Books { get; private set; } = new List<Book>();

    private Author() { }

    public Author(
        string firstName,
        string lastName,
        string biography,
        DateOnly birthday,
        DateOnly today,
        string? nationality)
    {
        UpdateFirstName(firstName);
        UpdateLastName(lastName);
        UpdateBiography(biography);
        UpdateBirthday(birthday, today);
        UpdateNationality(nationality);
    }

    public void UpdateFirstName(string firstName)
    {
        if (string.IsNullOrEmpty(firstName))
        {
            throw new DomainException("First name can't be empty");
        }

        if (firstName.Length < Constraints.FirstName.MinLength || firstName.Length > Constraints.FirstName.MaxLength)
        {
            throw new DomainException("Incorrect first name length");
        }

        FirstName = firstName;
    }

    public void UpdateLastName(string lastName)
    {
        if (string.IsNullOrEmpty(lastName))
        {
            throw new DomainException("Last name can't be empty");
        }

        if (lastName.Length < Constraints.LastName.MinLength || lastName.Length > Constraints.LastName.MaxLength)
        {
            throw new DomainException("Incorrect last name length");
        }

        LastName = lastName;
    }

    public void UpdateBiography(string? biography)
    {
        if (biography?.Length > Constraints.LastName.MaxLength)
        {
            throw new DomainException("Incorrect biography length");
        }

        Biography = biography;
    }

    public void UpdateBirthday(DateOnly birthday, DateOnly today)
    {
        if (birthday < Constraints.Birthday.MinDate || birthday > today)
        {
            throw new DomainException("Invalid birthday");
        }

        var age = (today.Year - birthday.Year);
        if (age < Constraints.Birthday.MinAge)
        {
            throw new DomainException("Invalid author's age");
        }

        Birthday = birthday;
    }

    public void UpdateNationality(string? nationality)
    {
        if (nationality?.Length > Constraints.Nationality.MaxLength)
        {
            throw new DomainException("Incorrect nationality length");
        }

        Nationality = nationality;
    }

    public void Update(Author author, DateOnly today)
    {
        UpdateFirstName(author.FirstName);
        UpdateLastName(author.LastName);
        UpdateBiography(author.Biography);
        UpdateBirthday(author.Birthday, today);
        UpdateNationality(author.Nationality);
    }
}
