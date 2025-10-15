using LibraryManagement;
using NUnit.Framework;
using System.Collections.Generic;

namespace NUnitTest
{
    public class NUnitTests
    {
        private BookService _service;

        [SetUp]
        public void Setup()
        {
            _service = new BookService();
        }

        [Test]
        public void AddBook_ShouldAddSuccessfully()
        {
            var book = new Book { Id = 1, Title = "C#", Author = "John" };

            _service.AddBook(book);

            var result = _service.GetBookById(1);

            Assert.IsNotNull(result);
            Assert.AreEqual("C#", result.Title);
        }

        [Test]
        public void GetBookById_ShouldReturnNull_WhenNotFound()
        {
            var result = _service.GetBookById(100);
            Assert.IsNull(result);
        }

        [Test]
        public void GetAllBooks_ShouldReturnAll()
        {
            _service.AddBook(new Book { Id = 1, Title = "C#", Author = "John" });
            _service.AddBook(new Book { Id = 2, Title = "Java", Author = "Doe" });

            var all = _service.GetAllBooks();

            Assert.AreEqual(2, all.Count);
        }

        [Test]
        public void RemoveBook_ShouldReturnTrue_WhenExists()
        {
            _service.AddBook(new Book { Id = 1, Title = "C#" });

            bool removed = _service.RemoveBook(1);

            Assert.IsTrue(removed);
        }

        [Test]
        public void RemoveBook_ShouldReturnFalse_WhenNotExists()
        {
            bool removed = _service.RemoveBook(100);

            Assert.IsFalse(removed);
        }

        [Test]
        public void AddBook_ShouldThrowException_WhenInvalid()
        {
            var ex = Assert.Throws<ArgumentException>(() => _service.AddBook(null));
            Assert.AreEqual("Book is invalid.", ex.Message);
        }

        [TestCase(1, "Python", "Alex")]
        [TestCase(2, "GoLang", "Tom")]
        public void AddBook_MultipleCases(int id, string title, string author)
        {
            var book = new Book { Id = id, Title = title, Author = author };

            _service.AddBook(book);

            var result = _service.GetBookById(id);

            Assert.AreEqual(title, result.Title);
        }
    }
}
