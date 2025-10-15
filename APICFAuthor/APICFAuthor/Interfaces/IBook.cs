using APICFAuthor.Models;

namespace APICFAuthor.Interfaces
{
    public interface IBook
    {
        Task<IEnumerable<Book>> GetBooksAsync();
    }
}
