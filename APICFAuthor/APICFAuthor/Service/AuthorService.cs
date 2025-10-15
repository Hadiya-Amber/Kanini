using APICFAuthor.Interfaces;
using APICFAuthor.Models;
using Microsoft.EntityFrameworkCore;

namespace APICFAuthor.Service
{
    public class AuthorService : IAuthor
    {
        private readonly AuthorDbContext _context;

        public AuthorService(AuthorDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Author>> GetAuthorsAsync()
        {
            return await _context.Authors.Include(a => a.Books).ToListAsync();
        }
    }
}
