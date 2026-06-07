namespace LibraryManagement.Models
{
    public class BookCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Navigation property nullable olmalıdır!
        public ICollection<Book>? Books { get; set; }
    }
}