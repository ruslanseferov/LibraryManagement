namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        public int PublishedYear { get; set; }

        // FK - Many-to-One
        public int BookCategoryId { get; set; }
        public BookCategory? BookCategory { get; set; }

        public int PublisherId { get; set; }
        public Publisher? Publisher { get; set; }

        // Many-to-Many
        public ICollection<BookAuthor>? BookAuthors { get; set; }
    }
}
