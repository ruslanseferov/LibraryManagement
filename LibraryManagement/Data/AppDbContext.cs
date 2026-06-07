using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<BookCategory> BookCategories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<AuthorContact> AuthorContacts { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<Publisher> Publishers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Many-to-Many composite key
            modelBuilder.Entity<BookAuthor>()
                .HasKey(ba => new { ba.BookId, ba.AuthorId });

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Book)
                .WithMany(b => b.BookAuthors)
                .HasForeignKey(ba => ba.BookId);

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Author)
                .WithMany(a => a.BookAuthors)
                .HasForeignKey(ba => ba.AuthorId);

            // One-to-One
            modelBuilder.Entity<Author>()
                .HasOne(a => a.AuthorContact)
                .WithOne(ac => ac.Author)
                .HasForeignKey<AuthorContact>(ac => ac.AuthorId);

            // Decimal precision
            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<BookCategory>().HasData(
                new BookCategory { Id = 1, Name = "Roman", Description = "Bədii ədəbiyyat" },
                new BookCategory { Id = 2, Name = "Elmi", Description = "Elmi kitablar" }
);

            modelBuilder.Entity<Publisher>().HasData(
                new Publisher { Id = 1, Name = "Şərq-Qərb", Address = "Bakı", Phone = "+994120000000" }
            );

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "Elçin", LastName = "İsmayılov", Bio = "Azərbaycan yazıçısı" },
                new Author { Id = 2, FirstName = "Anar", LastName = "Rzayev", Bio = "Tanınmış müəllif" }
            );

            modelBuilder.Entity<AuthorContact>().HasData(
                new AuthorContact { Id = 1, AuthorId = 1, Email = "elcin@mail.com", Phone = "+994501234567", Website = "https://elcin.az" },
                new AuthorContact { Id = 2, AuthorId = 2, Email = "anar@mail.com", Phone = "+994509876543", Website = "" }
            );
        }
    }
}
