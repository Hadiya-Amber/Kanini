using Microsoft.EntityFrameworkCore;

namespace APICFAuthor.Models
{
    public class AuthorDbContext:DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        public AuthorDbContext(DbContextOptions<AuthorDbContext> options) : base(options)
        { 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //fluent api
            modelBuilder.Entity<Author>()
                .HasKey(a => a.AuthorId);
            modelBuilder.Entity<Book>()
                .HasOne(d => d.Author)
                .WithMany(e => e.Books)
                .HasForeignKey(e => e.AuthorId);

            //seeding

            modelBuilder.Entity<Author>().HasData(
                new Author { AuthorId = 1, Name = "Amber" },
                new Author { AuthorId = 2, Name = "Charan" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = 1, Title = "Book 1", AuthorId = 1 },
                new Book { BookId = 2, Title = "Book 2", AuthorId = 1 },
                new Book { BookId = 3, Title = "Book 3", AuthorId = 2 }
            );
        }
        }
}
