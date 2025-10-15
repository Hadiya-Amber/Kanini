using APICFAuthor.Models;
using APICFAuthor.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APICFAuthor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }
        [HttpGet]
        public async Task<IEnumerable<Book>> Get()
        {
            return await _bookService.GetBooksAsync();
        }
    }

}
