using System;
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MiniLibrary.ConsoleApp.Dtos;

namespace MiniLibrary.ConsoleApp.Repos;

public class BookRepos
{
    SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    {
        DataSource = "localhost,1433",
        InitialCatalog = "MiniLibraryDb",
        UserID = "sa",
        Password = "sasa@123",
        TrustServerCertificate = true
    };

    public int Build(BookDto book)
    {
        const string sql = @"
            INSERT INTO [dbo].[TblBook] 
            VALUES (@BookName, @Author);
            ";

        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new { book.BookName, book.Author });
    }
    public List<BookDto> GetAll()
    {
        const string sql = "SELECT Id, BookName, Author FROM [dbo].[TblBook] ORDER BY Id;";

        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Query<BookDto>(sql).ToList();
    }

    public int Modify(BookDto book)
    {
        const string sql = @"
            UPDATE [dbo].[TblBook]
            SET BookName = @BookName, Author = @Author
            WHERE Id = @Id;
            ";

        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new { book.Id, book.BookName, book.Author });
    }
    public int Drop(int id)
    {
        const string sql = "DELETE FROM [dbo].[TblBook] WHERE Id = @Id";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new { Id = id });
    }
}
