using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MiniLibrary.ConsoleApp.Dtos;

namespace MiniLibrary.ConsoleApp.Repos;

public class RentalBookRepos
{
    private SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    {
        DataSource = "localhost,1433",
        InitialCatalog = "MiniLibraryDb",
        UserID = "sa",
        Password = "sasa@123",
        TrustServerCertificate = true
    };


    public int Build(RentalBookDto rental)
    {
        const string sql = @"
            INSERT INTO [dbo].[TblRentalBook] (CustomerId, BookId, DueAt)
            OUTPUT INSERTED.Id
            VALUES (@CustomerId, @BookId, @DueAt);
            ";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new
        {
            rental.CustomerId,
            rental.BookId,
            rental.DueAt
        });
    }

    public List<RentalBookDto> GetAll()
    {
        const string sql = @"
            SELECT Id, CustomerId, BookId, DueAt, RentedAt, ReturnedAt, RentalStatus
            FROM [dbo].[TblRentalBook]
            ORDER BY Id DESC;
            ";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Query<RentalBookDto>(sql).ToList();
    }

    public RentalBookDto FindById(int id)
    {
        const string sql = @"
            SELECT Id, CustomerId, BookId, DueAt, RentedAt, ReturnedAt, RentalStatus
            FROM [dbo].[TblRentalBook]
            WHERE Id = @Id;
            ";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Query<RentalBookDto>(sql, new { Id = id }).FirstOrDefault()!;
    }


    public int ReturnBook(int id, DateTime returnedAt)
    {
        const string sql = @"
            UPDATE [dbo].[TblRentalBook]
            SET ReturnedAt = @ReturnedAt,
                RentalStatus = CASE
                    WHEN @ReturnedAt > DueAt THEN 'Overdue'
                    ELSE 'Returned'
                END
            WHERE Id = @Id AND ReturnedAt IS NULL;
            ";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new { Id = id, ReturnedAt = returnedAt });
    }

    public int Modify(RentalBookDto rental)
    {
        const string sql = @"
            UPDATE [dbo].[TblRentalBook]
            SET CustomerId = @CustomerId,
                BookId = @BookId,
                DueAt = @DueAt,
                ReturnedAt = @ReturnedAt,
                RentalStatus = @RentalStatus
            WHERE Id = @Id;
            ";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new
        {
            rental.Id,
            rental.CustomerId,
            rental.BookId,
            rental.DueAt,
            rental.ReturnedAt,
            rental.RentalStatus
        });
    }

    public int Drop(int id)
    {
        const string sql = "DELETE FROM [dbo].[TblRentalBook] WHERE Id = @Id;";

        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        return db.Execute(sql, new { Id = id });
    }
}