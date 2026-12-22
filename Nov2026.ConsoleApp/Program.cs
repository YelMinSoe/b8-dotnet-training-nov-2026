
using Nov2026.ConsoleApp;
using Nov2026.ConsoleApp.Services;



// SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
// sqlConnectionStringBuilder.DataSource = "localhost,1433"; // server name(address)
// sqlConnectionStringBuilder.InitialCatalog = "Nov2026Db";
// sqlConnectionStringBuilder.UserID = "sa";
// sqlConnectionStringBuilder.Password = "sasa@123";
// sqlConnectionStringBuilder.TrustServerCertificate = true;

// SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
// sqlConnection.Open();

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
//         N'Aung Aung',
//         N'No. 27, University Avenue, Bahan, Yangon',
//          '2005-12-21',
//          'Male',
//          '09260556677',
//          'aungaung@example.com',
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
// sqlConnection.Close();

#endregion

#region Read
// SqlCommand cmd = new SqlCommand("select * from [dbo].[Tbl_Student] where DeleteFlag = 0", sqlConnection);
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

#region Update
// string query = @"UPDATE [dbo].[Tbl_Student]
//                  SET StudentName = 'Aung Kyaw', FatherName = 'U Hla' 
//                  WHERE StudentId =1004";

// SqlCommand cmd = new SqlCommand(query, sqlConnection);
// int result = cmd.ExecuteNonQuery();
// string message = result > 0 ? "Data updated successfully" : "Data updating successfully";
// Console.WriteLine(message);
// sqlConnection.Close();
#endregion

#region Edit (Show previous date to update)
// SqlCommand cmd = new SqlCommand("select * from [dbo].[Tbl_Student] WHERE StudentId = 1", sqlConnection);
// SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
// DataTable dt = new DataTable();
// sqlDataAdapter.Fill(dt);

// sqlConnection.Close();

// DataRow dr = dt.Rows[0];
// Console.WriteLine($"Name          :  {dr["StudentName"]}");
// Console.WriteLine($"Address       : {dr["Address"]} ");
// Console.WriteLine($"Date of birth : {dr["DateOfBirth"]} ");
// Console.WriteLine($"Father's name : {dr["FatherName"]} ");
#endregion

#region  Delete
// SqlCommand cmd = new SqlCommand("delete from [dbo].[Tbl_Student] where FatherName = 'U Lwin Oo' ", sqlConnection);
// int result = cmd.ExecuteNonQuery();
// string message = result > 0 ? "Deleted successfully" : "Deletion failed";
// Console.WriteLine(message);

// sqlConnection.Close();
#endregion


AdoDotNetService adoDotNetService = new AdoDotNetService();

// adoDotNetService.Create();
// adoDotNetService.Read();
// adoDotNetService.Edit();
// adoDotNetService.Update();
// adoDotNetService.Delete();

DapperService dapperService = new DapperService();

// dapperService.Read();
// dapperService.Edit();
// dapperService.Create();
// dapperService.Update();
// dapperService.Delete();
