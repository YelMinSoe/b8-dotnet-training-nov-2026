using System;
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Nov2026.ConsoleApp.Dtos;

namespace Nov2026.ConsoleApp.Services;

public class DapperService
{
    SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    {
        DataSource = "localhost,1433",
        InitialCatalog = "Nov2026Db",
        UserID = "sa",
        Password = "sasa@123",
        TrustServerCertificate = true

    };
    public void Read()
    {
        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        List<StudentDto> lst = db.Query<StudentDto>("select * from Tbl_Student").ToList();

        int rowNumber = 0;
        foreach (StudentDto student in lst)
        {
            Console.WriteLine($"Student name : {++rowNumber:00}. {student.StudentName}");
        }
    }

    public void Edit()
    {
        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        StudentDto student = db.Query<StudentDto>("select * from Tbl_Student where StudentId = 12 ").FirstOrDefault();

        if (student == null)
        {
            Console.WriteLine("Student not found!");
            return;
        }
        Console.WriteLine($"Studnet name : {student.StudentName}");

    }

    public void Create()
    {
        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        string query = @"INSERT INTO [dbo].[Tbl_Student]
            (
                [StudentName],
                [Address],
                [DateOfBirth],
                [Gender],
                [MobileNo],
                [Email],
                [FatherName],
                [CreatedDateTime],
                [CreatedBy],
                [ModifiedDateTime],
                [ModifiedBy],
                [DeleteFlag]
            ) VALUES 
            (
                N'Mg Toe Aung',
                N'No. 27, University Avenue, Bahan, Yangon',
                 '2005-12-21',
                 'Male',
                 '09260556677',
                 'toeaung@example.com',
                N'U Hla Moe',
                  GETDATE(),
                 'admin',
                  NULL,
                  NULL,
                  0
            ) ";
        int result = db.Execute(query);
        string message = result > 0 ? "Created successfully" : "Creation failed";
        Console.WriteLine(message);
    }

    public void Update()
    {
        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        string query = @"UPDATE [dbo].[Tbl_Student]
                         SET StudentName = N'Ma Hla Aung', FatherName = N'U Hla Myaing' ,Gender = 'Female'
                         WHERE StudentId =2002";
        int result = db.Execute(query);
        string message = result > 0 ? "Updated successfully" : "Updating failed";
        Console.WriteLine(message);

    }

    public void Delete()
    {
        IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        int result = db.Execute("delete from Tbl_Student where StudentId = 1007");
        string message = result > 0 ? "Deleted successfully" : "Deletion failed";
        Console.WriteLine(message);
    }
}

