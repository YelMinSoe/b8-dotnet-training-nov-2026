using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Nov2026.ConsoleApp;

internal class AdoDotNetService
{

    SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    {
        DataSource = "localhost,1433",
        InitialCatalog = "Nov2026Db",
        UserID = "sa",
        Password = "sasa@123",
        TrustServerCertificate = true

    };

    public void Create()
    {
        SqlConnection sqlConnection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        sqlConnection.Open();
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
                N'Aung Aung',
                N'No. 27, University Avenue, Bahan, Yangon',
                 '2005-12-21',
                 'Male',
                 '09260556677',
                 'aungaung@example.com',
                N'U Lwin Oo',
                  GETDATE(),
                 'admin',
                  NULL,
                  NULL,
                  0
            ) ";
        SqlCommand cmd = new SqlCommand(query, sqlConnection);
        int result = cmd.ExecuteNonQuery();
        string message = result > 0 ? "Data inserted successfully." : "Data insertion failed.";
        Console.WriteLine(message);
        sqlConnection.Close();

    }
    public void Read()
    {
        SqlConnection sqlConnection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        sqlConnection.Open();
        SqlCommand cmd = new SqlCommand("select * from [dbo].[Tbl_Student] where DeleteFlag = 0", sqlConnection);
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        sqlDataAdapter.Fill(dt);

        sqlConnection.Close();

        int rowNumber = 0;
        foreach (DataRow dr in dt.Rows)
        {
            Console.WriteLine($"Student Name : {++rowNumber:00}. {dr["StudentName"]}");
        }
    }

    public void Edit()
    {
        SqlConnection sqlConnection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        sqlConnection.Open();
        SqlCommand cmd = new SqlCommand("select * from [dbo].[Tbl_Student] WHERE StudentId = 1", sqlConnection);
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        sqlDataAdapter.Fill(dt);

        sqlConnection.Close();

        DataRow dr = dt.Rows[0];
        Console.WriteLine($"Name          :  {dr["StudentName"]}");
        Console.WriteLine($"Address       : {dr["Address"]} ");
        Console.WriteLine($"Date of birth : {dr["DateOfBirth"]} ");
        Console.WriteLine($"Father's name : {dr["FatherName"]} ");

    }

    public void Update()
    {
        SqlConnection sqlConnection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        sqlConnection.Open();
        string query = @"UPDATE [dbo].[Tbl_Student]
                         SET StudentName = N'Aung Aung', FatherName = N'U Soe' 
                         WHERE StudentId =1007";

        SqlCommand cmd = new SqlCommand(query, sqlConnection);
        int result = cmd.ExecuteNonQuery();
        string message = result > 0 ? "Data updated successfully" : "Data updating successfully";
        Console.WriteLine(message);
        sqlConnection.Close();
    }

    public void Delete()
    {
        SqlConnection sqlConnection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        sqlConnection.Open();
        SqlCommand cmd = new SqlCommand("delete from [dbo].[Tbl_Student] where StudentId = 1008 ", sqlConnection);
        int result = cmd.ExecuteNonQuery();
        string message = result > 0 ? "Deleted successfully" : "Deletion failed";
        Console.WriteLine(message);

        sqlConnection.Close();

    }



}
