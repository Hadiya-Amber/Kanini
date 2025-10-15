using APICFAuthor.Models;
using APICFAuthor.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APICFAuthor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly AuthorService _authorService;
        public AuthorController(AuthorService authorService)
        {
            _authorService = authorService;
        }
        [HttpGet]
        public async Task<IEnumerable<Author>> Get()
        {
            return await _authorService.GetAuthorsAsync();
        }
    }
}
