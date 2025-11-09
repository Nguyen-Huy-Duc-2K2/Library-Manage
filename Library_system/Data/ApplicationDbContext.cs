using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Library_system.Models;

namespace Library_system.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Book { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Patron> Patron { get; set; } = default!;
        public DbSet<Loan> Loan { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure LateFee precision
            builder.Entity<Loan>()
                .Property(l => l.LateFee)
                .HasPrecision(18, 2);

            // Prevent cascade delete for relationships
            builder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany()
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Loan>()
                .HasOne(l => l.Patron)
                .WithMany()
                .HasForeignKey(l => l.PatronId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Data
            SeedAuthors(builder);
            SeedBooks(builder);
            SeedPatrons(builder);
            SeedLoans(builder);


            // Seed User and Roles
            //SeedUserRole(builder);
        }


        private void SeedAuthors(ModelBuilder builder)
        {
            builder.Entity<Author>().HasData(
                new Author { AuthorId = 1, Name = "George Orwell", Biography = "English novelist and journalist.", Image = "george_orwell.jpg" },
                new Author { AuthorId = 2, Name = "J.K. Rowling", Biography = "British author, known for Harry Potter.", Image = "jk_rowling.jpg" }
            );
        }

        private void SeedBooks(ModelBuilder builder)
        {
            builder.Entity<Book>().HasData(
                new Book { BookId = 1, Title = "1984", Genre = "Dystopian", PublicationYear = 1949, ISBN = "978-3-17-149410-0", AuthorId = 1, IsEbook = false, FileLink = "", Image = "1984.jpg" },
                new Book { BookId = 2, Title = "Harry Potter and the Philosopher's Stone", Genre = "Fantasy", PublicationYear = 1997, ISBN = "928-0-7472-7356-5", AuthorId = 2, IsEbook = true, FileLink = "https://example.com/harry_potter_ebook.pdf", Image = "harry_potter.jpg" }
            );
        }

        private void SeedPatrons(ModelBuilder builder)
        {
            builder.Entity<Patron>().HasData(
                new Patron { PatronId = 1, Name = "John Rock", Email = "johnrock33@gmail.com", Phone = "163-416-7890", UserId = 1, PatronStatus = Patron_Status.Active, Image = "avatar1.jpg" },
                new Patron { PatronId = 2, Name = "Joe Bro", Email = "j0e3432@gmail.com", Phone = "987-654-3710", UserId = 2, PatronStatus = Patron_Status.Banned, Image = "avatar2.jpg" }
            );
        }

        private void SeedLoans(ModelBuilder builder)
        {
            builder.Entity<Loan>().HasData(
                new Loan
                {
                    LoanId = 1,
                    BookId = 1,
                    PatronId = 1,
                    LoanDate = new DateTime(2023, 12, 1),
                    DueDate = new DateTime(2023, 12, 15),
                    ReturnDate = null,
                    LateFee = 0.0m,
                    LoanStatus = Loan_Status.Active
                },
                new Loan
                {
                    LoanId = 2,
                    BookId = 2,
                    PatronId = 2,
                    LoanDate = new DateTime(2023, 11, 1),
                    DueDate = new DateTime(2023, 11, 15),
                    ReturnDate = new DateTime(2023, 11, 16),
                    LateFee = 5.0m,
                    LoanStatus = Loan_Status.Returned
                }
            );
        }
    }
}
