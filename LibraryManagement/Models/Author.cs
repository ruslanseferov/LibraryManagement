namespace LibraryManagement.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Bio { get; set; }

        // One-to-One
        public AuthorContact? AuthorContact { get; set; }

        // Many-to-Many
        public ICollection<BookAuthor>? BookAuthors { get; set; }
    }
}
