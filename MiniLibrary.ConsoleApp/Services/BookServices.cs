using System;
using MiniLibrary.ConsoleApp.Dtos;
using MiniLibrary.ConsoleApp.Repos;

namespace MiniLibrary.ConsoleApp.Services;

public class BookServices
{
    private BookRepos _bookRepos = new BookRepos();
    public void Build()
    {
        Console.Write("Enter book name : ");
        string bookName = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Enter author : ");
        string author = (Console.ReadLine() ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(bookName) || string.IsNullOrWhiteSpace(author))
        {
            Console.WriteLine("Book name and author are required.");
            return;
        }

        BookDto book = new BookDto
        {
            BookName = bookName,
            Author = author
        };

        int result = _bookRepos.Build(book);
        Console.WriteLine(result > 0 ? "Created book successfully." : "Creation failed.");

    }
    public void GetAll()
    {


        List<BookDto> books = _bookRepos.GetAll();
        if (books.Count <= 0)
        {
            Console.WriteLine("No books found.");
            return;
        }

        foreach (BookDto book in books)
        {
            Console.WriteLine($"Name : {book.BookName} |  Author :  {book.Author}");
        }

    }

    public void Modify()
    {
        Console.Write("Enter Id to update book : ");
        int Id = int.Parse(Console.ReadLine());

        Console.Write("Enter new book name : ");
        string bookName = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Enter new author : ");
        string author = (Console.ReadLine() ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(bookName) || string.IsNullOrWhiteSpace(author))
        {
            Console.WriteLine("Book name and author are required.");
            return;
        }

        BookDto book = new BookDto
        {
            Id = Id,
            BookName = bookName,
            Author = author
        };


        int result = _bookRepos.Modify(book);
        Console.WriteLine(result > 0 ? "Updated book successfully." : "Book not found.");

    }
    public void Drop()
    {
        Console.Write("Enter Id to drop book : ");
        int Id = int.Parse(Console.ReadLine());
        int result = _bookRepos.Drop(Id);
        Console.WriteLine(result > 0 ? "Deleted book successfully." : "Book not found.");

    }
}
