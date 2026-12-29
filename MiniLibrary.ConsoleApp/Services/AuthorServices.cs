using System;
using Microsoft.Data.SqlClient;
using MiniLibrary.ConsoleApp.Dtos;
using MiniLibrary.ConsoleApp.Repos;

namespace MiniLibrary.ConsoleApp.Services;

public class AuthorService
{
    private AuthorRepos _authorRepos = new AuthorRepos();

    public void Build()
    {
        Console.Write("Enter Book Id : ");
        int bookId = int.Parse(Console.ReadLine()!);

        Console.Write("Enter author name : ");
        string authorName = (Console.ReadLine() ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(authorName))
        {
            Console.WriteLine("Author name is required.");
            return;
        }

        AuthorDto author = new AuthorDto
        {
            BookId = bookId,
            AuthorName = authorName
        };


        int result = _authorRepos.Build(author);
        Console.WriteLine(result > 0 ? $"Created author successfully" : "Creation failed.");


    }

    public void GetAll()
    {
        List<AuthorDto> authors = _authorRepos.GetAll();
        if (authors.Count == 0)
        {
            Console.WriteLine("No authors found.");
            return;
        }

        foreach (AuthorDto author in authors)
        {
            Console.WriteLine($"{author.Id} | BookId: {author.BookId} | {author.AuthorName}");
        }


    }

    public void Modify()
    {
        Console.Write("Enter Author Id to update : ");
        int id = int.Parse(Console.ReadLine()!);

        AuthorDto author = _authorRepos.FindById(id);
        if (author is null)
        {
            Console.WriteLine("Author not found.");
            return;
        }

        Console.Write($"New Book Id ({author.BookId}): ");
        string bookIdInput = (Console.ReadLine() ?? string.Empty).Trim();
        int bookId = author.BookId;

        Console.Write($"New author name ({author.AuthorName}): ");
        string nameInput = (Console.ReadLine() ?? string.Empty).Trim();
        string authorName = string.IsNullOrWhiteSpace(nameInput) ? author.AuthorName : nameInput;

        if (authorName.Length > 100)
        {
            Console.WriteLine("Author name exceeds 100 characters.");
            return;
        }

        var updated = new AuthorDto
        {
            Id = author.Id,
            BookId = bookId,
            AuthorName = authorName
        };

        int result = _authorRepos.Modify(updated);
        Console.WriteLine(result > 0 ? "Updated author successfully." : "Update failed.");


    }

    public void Drop()
    {
        Console.Write("Enter Author Id to delete : ");
        int id = int.Parse(Console.ReadLine()!);

        int result = _authorRepos.Drop(id);
        Console.WriteLine(result > 0 ? "Deleted author successfully." : "Author not found.");


    }
}