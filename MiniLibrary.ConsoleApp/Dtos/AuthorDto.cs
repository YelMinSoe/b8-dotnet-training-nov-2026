using System;

namespace MiniLibrary.ConsoleApp.Dtos;

public class AuthorDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}
