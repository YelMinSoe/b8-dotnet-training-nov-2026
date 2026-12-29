using System;
using System.Globalization;
using Microsoft.Data.SqlClient;
using MiniLibrary.ConsoleApp.Dtos;
using MiniLibrary.ConsoleApp.Repos;

namespace MiniLibrary.ConsoleApp.Services;

public class RentalBookService
{
    private RentalBookRepos _rentalRepos = new RentalBookRepos();
    private string[] AllowedStatuses = ["Renting", "Returned", "Overdue"];

    public void Build()
    {
        Console.Write("Enter Customer Id : ");
        int customerId = int.Parse(Console.ReadLine()!);

        Console.Write("Enter Book Id : ");
        int bookId = int.Parse(Console.ReadLine()!);

        Console.Write("Enter rental days (e.g. 7) : ");
        int days = int.Parse(Console.ReadLine()!);
        if (days <= 0)
        {
            Console.WriteLine("Rental days must be greater than 0.");
            return;
        }

        RentalBookDto rental = new RentalBookDto
        {
            CustomerId = customerId,
            BookId = bookId,
            DueAt = DateTime.Now.AddDays(days)
        };

        int newId = _rentalRepos.Build(rental);
        Console.WriteLine(newId > 0 ? $"Rental created successfully. Id: {newId}" : "Rental creation failed.");


    }

    public void GetAll()
    {

        List<RentalBookDto> rentals = _rentalRepos.GetAll();
        if (rentals.Count == 0)
        {
            Console.WriteLine("No rental records found.");
            return;
        }

        foreach (RentalBookDto rental in rentals)
        {
            string returned = rental.ReturnedAt.HasValue ? rental.ReturnedAt.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            Console.WriteLine(
                $"{rental.Id} | Cust:{rental.CustomerId} | Book:{rental} | Status:{rental.RentalStatus} | Due:{rental.DueAt:yyyy-MM-dd} | Returned:{returned}");
        }


    }

    public void ReturnBook()
    {
        Console.Write("Enter Rental Id to return : ");
        int id = int.Parse(Console.ReadLine()!);

        RentalBookDto? rentalBook = _rentalRepos.FindById(id);
        if (rentalBook is null)
        {
            Console.WriteLine("Rental record not found.");
            return;
        }

        if (rentalBook.ReturnedAt.HasValue)
        {
            Console.WriteLine("This book is already returned.");
            return;
        }

        int result = _rentalRepos.ReturnBook(id, DateTime.Now);
        Console.WriteLine(result > 0 ? "Book returned successfully." : "Return failed.");


    }

    public void Modify()
    {
        Console.Write("Enter Rental Id to update : ");

        int id = int.Parse(Console.ReadLine()!);

        RentalBookDto? rentalBook = _rentalRepos.FindById(id);
        if (rentalBook is null)
        {
            Console.WriteLine("Rental record not found.");
            return;
        }

        Console.Write($"New DueAt (yyyy-MM-dd) [{rentalBook.DueAt:yyyy-MM-dd}]: ");
        string dueInput = (Console.ReadLine() ?? string.Empty).Trim();
        DateTime dueAt = rentalBook.DueAt;
        if (!string.IsNullOrWhiteSpace(dueInput))
        {
            if (!DateTime.TryParseExact(dueInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dueAt))
            {
                Console.WriteLine("Invalid date format. Use yyyy-MM-dd.");
                return;
            }
        }

        Console.Write($"New Status (Renting/Returned/Overdue) [{rentalBook.RentalStatus}]: ");
        string statusInput = (Console.ReadLine() ?? string.Empty).Trim();
        string status = string.IsNullOrWhiteSpace(statusInput) ? rentalBook.RentalStatus : statusInput;
        if (!AllowedStatuses.Contains(status))
        {
            Console.WriteLine("Invalid status. Use Renting, Returned, or Overdue.");
            return;
        }

        var updated = new RentalBookDto
        {
            Id = rentalBook.Id,
            CustomerId = rentalBook.CustomerId,
            BookId = rentalBook.BookId,
            DueAt = dueAt,
            RentedAt = rentalBook.RentedAt,
            ReturnedAt = rentalBook.ReturnedAt,
            RentalStatus = status
        };

        int result = _rentalRepos.Modify(updated);
        Console.WriteLine(result > 0 ? "Updated rental successfully." : "Update failed.");


    }

    public void Drop()
    {
        Console.Write("Enter Rental Id to delete : ");
        int id = int.Parse(Console.ReadLine()!);

        int rows = _rentalRepos.Drop(id);
        Console.WriteLine(rows > 0 ? "Deleted rental record." : "Rental record not found.");


    }
}