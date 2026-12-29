using System;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using Dapper;
using Microsoft.Data.SqlClient;
using MiniLibrary.ConsoleApp.Dtos;

namespace MiniLibrary.ConsoleApp.Repos;

public class CustomerRepos
{

    SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    {
        DataSource = "localhost,1433",
        InitialCatalog = "MiniLibraryDb",
        UserID = "sa",
        Password = "sasa@123",
        TrustServerCertificate = true
    };
    public int build(CustomerDto cd)
    {
        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        return db.Execute(
        "INSERT INTO TblCustomer (CustomerName, CustomerPhone, CustomerAddress, CustomerRole) VALUES (@CustomerName, @CustomerPhone, @CustomerAddress, @CustomerRole)",
        new { cd.CustomerName, cd.CustomerPhone, cd.CustomerAddress, CustomerRole = cd.CustomerRole ?? "CUSTOMER" });

    }

    public int drop(int Id)
    {
        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        return db.Execute("delete from TblCustomer where Id = @Id", new { Id = Id });

    }
    public CustomerDto findCustomerById(int Id)
    {
        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        return db.Query<CustomerDto>("select * from TblCustomer where Id=@Id ", new { Id = Id }).FirstOrDefault();
    }
    public int modify(CustomerDto c)
    {
        const string sql = """
        UPDATE [dbo].[TblCustomer]
        SET CustomerName = @CustomerName,
            CustomerPhone = @CustomerPhone,
            CustomerAddress = @CustomerAddress,
            CustomerRole = @CustomerRole
        WHERE Id = @Id;
        """;

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new
        {
            c.Id,
            c.CustomerName,
            c.CustomerPhone,
            c.CustomerAddress,
            CustomerRole = c.CustomerRole ?? "CUSTOMER"
        });
    }

}
