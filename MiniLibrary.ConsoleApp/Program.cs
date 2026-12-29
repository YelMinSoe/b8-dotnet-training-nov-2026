

using MiniLibrary.ConsoleApp.Services;

// Customers
CustomerServices customerServices = new CustomerServices();
// customerServices.build();
// customerServices.drop();
// customerServices.Edit();
// customerServices.modify();

// Books
BookServices bookServices = new BookServices();
// bookServices.Build();
// bookServices.GetAll();
// bookServices.Modify();
// bookServices.Drop();

// Authors
AuthorService authorService = new AuthorService();
authorService.Build();
