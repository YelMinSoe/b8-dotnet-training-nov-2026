using System;

namespace MiniLibrary.ConsoleApp.Dtos;

public class BookDto
{
    public int Id { get; set; }
    public string BookName { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
}
