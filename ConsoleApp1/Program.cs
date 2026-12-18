
using System;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    // Question 1
    private string password = "secret";

    // Question 2
    internal int copiesInStock = 5;

    // Question 3
    public string Title;

    // Question 4
    public Genre BookGenre { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Book book = new Book();

        // Question 1: Private field
        // Console.WriteLine(book.password);
        // Error because password is private.

        // Question 2: Internal field
        Console.WriteLine(book.copiesInStock);

        // Question 3: Public field
        book.Title = "C# Programming";
        Console.WriteLine(book.Title);

        // Question 4: Declaring an enum
        book.BookGenre = Genre.Science;
        Console.WriteLine(book.BookGenre);

        // Question 5: Underlying integer values
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        // Question 6: Integer to enum
        int genreNumber = 1;
        Genre genre1 = (Genre)genreNumber;
        Console.WriteLine(genre1);

        // Question 7: Enum to string
        Genre genre2 = Genre.Fiction;
        string genreText1 = genre2.ToString();
        Console.WriteLine(genreText1);

        // Question 8: Parsing a valid genre
        string genreText2 = "Science";
        Genre genre3 = (Genre)Enum.Parse(typeof(Genre), genreText2);
        Console.WriteLine(genre3);

        // Question 9: Handling an unknown genre
        string genreText3 = "Mystery";

        if (Enum.TryParse(genreText3, out Genre genre4)
            && Enum.IsDefined(typeof(Genre), genre4))
        {
            Console.WriteLine(genre4);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
