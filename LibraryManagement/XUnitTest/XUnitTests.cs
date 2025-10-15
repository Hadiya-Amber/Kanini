using LibraryManagement;
using System;
using System.Collections.Generic;
using Xunit;

namespace XUnitTest
{
    public class XUnitTests
    {
        private readonly BookService _service;

        public XUnitTests()
        {
            _service = new BookService(); 
        }

        [Fact]
        public void AddBook_ValidBook_AddsBook()
        {
            var book = new Book { Id = 1, Title = "Test Book" };

            _service.AddBook(book);

            var result = _service.GetBookById(1);
            Assert.NotNull(result);
            Assert.Equal("Test Book", result.Title);
        }

        [Fact]
        public void AddBook_InvalidBook_ThrowsException()
        {
            var book = new Book { Id = 2, Title = "" };

            var ex = Assert.Throws<ArgumentException>(() => _service.AddBook(book));
            Assert.Equal("Book is invalid.", ex.Message);
        }

        [Fact]
        public void GetAllBooks_ReturnsAllAddedBooks()
        {
            _service.AddBook(new Book { Id = 1, Title = "A" });
            _service.AddBook(new Book { Id = 2, Title = "B" });

            var books = _service.GetAllBooks();

            Assert.Equal(2, books.Count);
        }

        [Fact]
        public void RemoveBook_ValidId_RemovesBook()
        {
            _service.AddBook(new Book { Id = 1, Title = "ToRemove" });

            bool removed = _service.RemoveBook(1);

            Assert.True(removed);
            Assert.Null(_service.GetBookById(1));
        }

        [Fact]
        public void RemoveBook_InvalidId_ReturnsFalse()
        {
            bool result = _service.RemoveBook(999);

            Assert.False(result);
        }
    }
}
