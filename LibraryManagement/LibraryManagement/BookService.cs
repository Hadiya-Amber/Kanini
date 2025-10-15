using LibraryManagement;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagement
{
    public class BookService
    {
        private List<Book> _books = new List<Book>();

        public void AddBook(Book book)
        {
            if (book == null || string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Book is invalid.");

            _books.Add(book);
        }

        public Book GetBookById(int id)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public bool RemoveBook(int id)
        {
            var book = GetBookById(id);
            if (book != null)
            {
                _books.Remove(book);
                return true;
            }
            return false;
        }
    }
}
