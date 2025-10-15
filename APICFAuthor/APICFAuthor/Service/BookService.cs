using APICFAuthor.Interfaces;
using APICFAuthor.Models;
using Microsoft.EntityFrameworkCore;

namespace APICFAuthor.Service
{
    public class BookService : IBook
    {
        private readonly AuthorDbContext _context;

        public BookService(AuthorDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Book>> GetBooksAsync()
        {
            return await _context.Books.Include(b => b.Author).ToListAsync();
        }
    }
}
