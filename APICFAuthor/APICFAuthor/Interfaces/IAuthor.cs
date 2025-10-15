using APICFAuthor.Models;

namespace APICFAuthor.Interfaces
{
    public interface IAuthor
    {
        Task<IEnumerable<Author>> GetAuthorsAsync();
       
    }
}
