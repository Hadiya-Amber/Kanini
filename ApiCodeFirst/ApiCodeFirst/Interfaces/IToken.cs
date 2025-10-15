using ApiCodeFirst.Models;

namespace ApiCodeFirst.Interfaces
{
    public interface IToken
    {
        public string GenerateToken(User user);
    }
}
