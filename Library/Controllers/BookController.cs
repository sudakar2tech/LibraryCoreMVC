using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Library.Models;
using Microsoft.Data.SqlClient;

namespace Library.Controllers
{
    public class BookController : Controller
    {
        private readonly string _connectionString;

        public BookController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        }


           // GET: BookController/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Books = await GetBooksAsync();
            return View();
        }


        // POST: BookController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Books = await GetBooksAsync();
                return View(book);
            }

            const string sql = "INSERT INTO Books (Title, Author, Email, Year, Price) VALUES (@Title, @Author, @Email, @Year, @Price);";
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Title", book.Title);
            command.Parameters.AddWithValue("@Author", book.Author);
            command.Parameters.AddWithValue("@Email", book.Email);
            command.Parameters.AddWithValue("@Year", book.Year);
            command.Parameters.AddWithValue("@Price", book.Price);
            await command.ExecuteNonQueryAsync();

            return RedirectToAction(nameof(Create));
        }

        private async Task<List<Book>> GetBooksAsync()
        {
            const string sql = "SELECT Id, Title, Author, Email, Year, Price FROM Books;";
            var books = new List<Book>();

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                books.Add(new Book
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Title = Convert.ToString(reader["Title"]) ?? string.Empty,
                    Author = Convert.ToString(reader["Author"]) ?? string.Empty,
                    Email = Convert.ToString(reader["Email"]) ?? string.Empty,
                    Year = Convert.ToString(reader["Year"]) ?? string.Empty,
                    Price = Convert.ToDecimal(reader["Price"])
                });
            }

            return books;
        }

    }
}
