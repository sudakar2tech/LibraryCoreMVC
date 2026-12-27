namespace Library.Models
{
    public class Book
    {
        // Database-generated primary key.
        public int Id { get; set; }

        // Book title; defaults to an empty string so it is never null.
        public string Title { get; set; } = "";

        // Author name; defaults to an empty string so it is never null.
        public string Author { get; set; } = "";

        public string Email { get; set; }

        // Year the book was published.
        public string Year { get; set; }

        // Book price, stored as a decimal for currency values.
        public decimal Price { get; set; }

    }
}
