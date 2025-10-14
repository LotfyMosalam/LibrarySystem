using Xunit;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Core.Entities;
using Library.Core.Enums;
using Library.Application.DTOs.Books;
using Library.Application.Interfaces;

namespace Library.Tests.Unit.Services
{
    public class BookServiceTests
    {
        private readonly Mock<IBookRepository> _repoMock;
        private readonly Mock<IUnitOfWork> _unitMock;
        private readonly BookService _service;

        public BookServiceTests()
        {
            _repoMock = new Mock<IBookRepository>();
            _unitMock = new Mock<IUnitOfWork>();
            _service = new BookService(_repoMock.Object, _unitMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnMappedBooks()
        {
            // Arrange
            var books = new List<Book>
            {
                new Book
                {
                    Id = Guid.NewGuid(),
                    Title = "Book 1",
                    ISBN = "123",
                    Edition = "1st",
                    PublicationYear = 2020,
                    Summary = "Test Summary",
                    Status = BookStatus.Available,
                    Publisher = new Publisher { Name = "Pub 1" },
                    Language = new Language { Name = "English" },
                    BookAuthors = new List<BookAuthor>
                    {
                        new BookAuthor { Author = new Author { FirstName = "Author1" } }
                    },
                    BookCategories = new List<BookCategory>
                    {
                        new BookCategory { Category = new Category { Name = "Fiction" } }
                    }
                }
            };

            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(books);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("Book 1", result[0].Title);
            Assert.Contains("Author1", result[0].Authors);
            Assert.Contains("Fiction", result[0].Categories);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenBookNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Book?)null);

            var result = await _service.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddBook_AndReturnId()
        {
            // Arrange
            var dto = new CreateBookDto
            {
                Title = "New Book",
                ISBN = "456",
                Status = "Available",
                AuthorIds = new List<Guid> { Guid.NewGuid() },
                CategoryIds = new List<Guid> { Guid.NewGuid() }
            };

            _repoMock.Setup(r => r.AddAsync(It.IsAny<Book>())).Returns(Task.CompletedTask);
            _unitMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);


            // Act
            var id = await _service.CreateAsync(dto);

            // Assert
            Assert.NotEqual(Guid.Empty, id);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<Book>()), Times.Once);
            _unitMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenBookNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Book?)null);

            var dto = new UpdateBookDto { Id = Guid.NewGuid(), Title = "Updated" };
            var result = await _service.UpdateAsync(dto);

            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateBook_WhenExists()
        {
            var book = new Book { Id = Guid.NewGuid(), Title = "Old" };
            _repoMock.Setup(r => r.GetByIdAsync(book.Id)).ReturnsAsync(book);

            var dto = new UpdateBookDto
            {
                Id = book.Id,
                Title = "New Title",
                AuthorIds = new List<Guid> { Guid.NewGuid() },
                CategoryIds = new List<Guid> { Guid.NewGuid() }
            };

            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Book>())).Returns(Task.CompletedTask);
            _unitMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);


            var result = await _service.UpdateAsync(dto);

            Assert.True(result);
            Assert.Equal("New Title", book.Title);
            _repoMock.Verify(r => r.UpdateAsync(book), Times.Once);
            _unitMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenBookNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Book?)null);

            var result = await _service.DeleteAsync(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDelete_WhenBookExists()
        {
            var book = new Book { Id = Guid.NewGuid(), Title = "Test" };
            _repoMock.Setup(r => r.GetByIdAsync(book.Id)).ReturnsAsync(book);

            _repoMock.Setup(r => r.DeleteAsync(book)).Returns(Task.CompletedTask);
            _unitMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);


            var result = await _service.DeleteAsync(book.Id);

            Assert.True(result);
            _repoMock.Verify(r => r.DeleteAsync(book), Times.Once);
            _unitMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetByStatusAsync_ShouldReturnBooks_WhenStatusValid()
        {
            var books = new List<Book>
            {
                new Book { Id = Guid.NewGuid(), Title = "Book 1", Status = BookStatus.Available }
            };

            _repoMock.Setup(r => r.GetByStatusAsync(BookStatus.Available)).ReturnsAsync(books);

            var result = await _service.GetByStatusAsync("Available");

            Assert.Single(result);
            Assert.Equal("Book 1", result[0].Title);
        }

        [Fact]
        public async Task GetByStatusAsync_ShouldReturnEmpty_WhenStatusInvalid()
        {
            var result = await _service.GetByStatusAsync("InvalidStatus");
            Assert.Empty(result);
        }

        [Fact]
        public async Task SearchAsync_ShouldReturnMatchingBooks()
        {
            var books = new List<Book>
            {
                new Book { Id = Guid.NewGuid(), Title = "C# Basics", Status = BookStatus.Available }
            };

            _repoMock.Setup(r => r.SearchAsync("C#", null, null)).ReturnsAsync(books);

            var result = await _service.SearchAsync("C#", null, null);

            Assert.Single(result);
            Assert.Equal("C# Basics", result[0].Title);
        }
    }
}
