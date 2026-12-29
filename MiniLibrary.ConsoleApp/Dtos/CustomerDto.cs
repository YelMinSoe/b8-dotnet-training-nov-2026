using System;
using System.Net.Sockets;

namespace MiniLibrary.ConsoleApp.Dtos;

public class CustomerDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;
    public string CustomerRole { get; set; } = "CUSTOMER";
}
