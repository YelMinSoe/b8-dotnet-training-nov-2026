using System;

namespace MiniLibrary.ConsoleApp.Dtos;

public class RentalBookDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int BookId { get; set; }
    public DateTime DueAt { get; set; }
    public DateTime RentedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string RentalStatus { get; set; } = "Renting";
}
