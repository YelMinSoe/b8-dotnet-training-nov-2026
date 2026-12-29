using System;
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MiniLibrary.ConsoleApp.Dtos;

namespace MiniLibrary.ConsoleApp.Repos;

public class AuthorRepos
{
    private SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    {
        DataSource = "localhost,1433",
        InitialCatalog = "MiniLibraryDb",
        UserID = "sa",
        Password = "sasa@123",
        TrustServerCertificate = true
    };
    public int Build(AuthorDto author)
    {
        const string sql = @"
            INSERT INTO [dbo].[TblAuthor] (BookId, AuthorName)
            OUTPUT INSERTED.Id
            VALUES (@BookId, @AuthorName);
            ";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new { author.BookId, author.AuthorName });
    }
    public List<AuthorDto> GetAll()
    {
        const string sql = "SELECT Id, BookId, AuthorName FROM [dbo].[TblAuthor] ORDER BY Id;";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Query<AuthorDto>(sql).ToList();
    }

    public AuthorDto FindById(int id)
    {
        const string sql = "SELECT Id, BookId, AuthorName FROM [dbo].[TblAuthor] WHERE Id = @Id;";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Query<AuthorDto>(sql, new { Id = id }).FirstOrDefault()!;
    }

    public int Modify(AuthorDto author)
    {
        const string sql = @"
            UPDATE [dbo].[TblAuthor]
            SET BookId = @BookId,
                AuthorName = @AuthorName
            WHERE Id = @Id;
            ";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new { author.Id, author.BookId, author.AuthorName });
    }

    public int Drop(int id)
    {
        const string sql = "DELETE FROM [dbo].[TblAuthor] WHERE Id = @Id;";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new { Id = id });
    }
}
