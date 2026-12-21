using System.Data;
using Microsoft.Data.SqlClient;



SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
sqlConnectionStringBuilder.DataSource = "localhost,1433"; // server name(address)
sqlConnectionStringBuilder.InitialCatalog = "Nov2026Db";
sqlConnectionStringBuilder.UserID = "sa";
sqlConnectionStringBuilder.Password = "sasa@123";
sqlConnectionStringBuilder.TrustServerCertificate = true;

SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
sqlConnection.Open();
#region Create
// string query = @"INSERT INTO [dbo].[Tbl_Student] 
//     (
//         [StudentName],
//         [Address],
//         [DateOfBirth],
//         [Gender],
//         [MobileNo],
//         [Email],
//         [FatherName],
//         [CreatedDateTime],
//         [CreatedBy],
//         [ModifiedDateTime],
//         [ModifiedBy],
//         [DeleteFlag]
//     ) VALUES 
//     (
//         N'Mg Sithu Lwin',
//         N'No. 27, University Avenue, Bahan, Yangon',
//          '2005-12-21',
//          'Male',
//          '09260556677',
//          'sithulwin@example.com',
//         N'U Lwin Oo',
//           GETDATE(),
//          'admin',
//           NULL,
//           NULL,
//           0
//     ) ";
// SqlCommand cmd = new SqlCommand(query, sqlConnection);
// int result = cmd.ExecuteNonQuery();
// string message = result > 0 ? "Data inserted successfully." : "Data insertion failed.";
// Console.WriteLine(message);
#endregion

#region Read
// SqlCommand cmd = new SqlCommand("select * from Tbl_Student", sqlConnection);
// SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
// DataTable dt = new DataTable();
// sqlDataAdapter.Fill(dt);

// sqlConnection.Close();

// int rowNumber = 0;
// foreach (DataRow dr in dt.Rows)
// {
//     Console.WriteLine($"Student Name : {++rowNumber:00}. {dr["StudentName"]}");
// }
#endregion


sqlConnection.Close();