using System;
using System.Reflection.Metadata;
using MiniLibrary.ConsoleApp.Dtos;
using MiniLibrary.ConsoleApp.Repos;

namespace MiniLibrary.ConsoleApp.Services;

public class CustomerServices
{
    CustomerRepos customerRepos = new CustomerRepos();


    public void build()
    {


        Console.Write("Enter customer name : ");
        string customerName = Console.ReadLine();

        Console.Write("Enter customer phone number : ");
        string customerPhone = Console.ReadLine();

        Console.Write("Enter customer address : ");
        string customerAddress = Console.ReadLine();
        CustomerDto customerData = new CustomerDto
        {
            CustomerName = customerName,
            CustomerPhone = customerPhone,
            CustomerAddress = customerAddress,
            CustomerRole = "CUSTOMER"
        };
        int result = customerRepos.build(customerData);
        string message = result > 0 ? "Crated new customer successfully" : "Creation new cusotmer failed";
        Console.WriteLine(message);
    }
    public void drop()
    {
        Console.Write("Enter Id where you want to drop customer : ");
        int Id = int.Parse(Console.ReadLine());

        CustomerDto customer = customerRepos.findCustomerById(Id);
        if (customer == null)
        {
            Console.Write("Customer not found!");
            return;
        }
        string message = customerRepos.drop(Id) > 0 ? "Delete customer successfully" : "Deletion customer failed";
        Console.WriteLine(message);
    }
    public void Edit()
    {
        Console.Write("Enter Id where you want to edit customer : ");
        int Id = int.Parse(Console.ReadLine());

        CustomerDto customer = customerRepos.findCustomerById(Id);
        if (customer == null)
        {
            Console.Write("Customer not found!");
            return;
        }
        Console.WriteLine($"Customer name    : {customer.CustomerName}");
        Console.WriteLine($"Customer phone   : {customer.CustomerPhone}");
        Console.WriteLine($"Customer address : {customer.CustomerAddress}");

    }
    public void modify()
    {
        Console.Write("Enter Id to update customer : ");
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("Invalid Id.");
            return;
        }

        CustomerDto customer = customerRepos.findCustomerById(id);
        if (customer == null)
        {
            Console.WriteLine("Customer not found!");
            return;
        }

        Console.Write($"New name ({customer.CustomerName}): ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write($"New phone ({customer.CustomerPhone}): ");
        string phone = Console.ReadLine() ?? string.Empty;

        Console.Write($"New address ({customer.CustomerAddress}): ");
        string address = Console.ReadLine() ?? string.Empty;

        Console.Write($"New role ({customer.CustomerRole}): ");
        string role = Console.ReadLine() ?? string.Empty;

        CustomerDto customerDto = new CustomerDto
        {
            Id = customer.Id,
            CustomerName = string.IsNullOrWhiteSpace(name) ? customer.CustomerName : name.Trim(),
            CustomerPhone = string.IsNullOrWhiteSpace(phone) ? customer.CustomerPhone : phone.Trim(),
            CustomerAddress = string.IsNullOrWhiteSpace(address) ? customer.CustomerAddress : address.Trim(),
            CustomerRole = string.IsNullOrWhiteSpace(role) ? customer.CustomerRole : role.Trim()
        };
        string message = customerRepos.modify(customerDto) > 0 ? "Updated successfully" : "Updating failed";
        Console.Write(message);
    }


}
