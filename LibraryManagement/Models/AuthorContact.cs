namespace LibraryManagement.Models
{
    public class AuthorContact
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Website { get; set; }

        // FK - One-to-One
        public int AuthorId { get; set; }
        public Author Author { get; set; }
    }
}
