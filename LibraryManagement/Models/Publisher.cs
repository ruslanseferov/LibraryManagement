namespace LibraryManagement.Models
{
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }

        // Navigation
        public ICollection<Book>? Books { get; set; }
    }
}
