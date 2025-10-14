using Library.Application.DTOs.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        // Get all books
        [HttpGet]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var books = await _service.GetAllAsync();
            return Ok(books);
        }

        // Get book by ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _service.GetByIdAsync(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        // Create new book
        [HttpPost]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Create(CreateBookDto dto)
        {
            var id = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        // Update book
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Update(Guid id, UpdateBookDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");

            var success = await _service.UpdateAsync(dto);
            if (!success) return NotFound();

            return NoContent();
        }

        // Delete book
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();

            return NoContent();
        }

        // Search books by title, author, category
        [HttpGet("search")]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> Search([FromQuery] string? title, [FromQuery] string? author, [FromQuery] string? category)
        {
            var results = await _service.SearchAsync(title, author, category);
            return Ok(results);
        }

        // Get books by status (In/Out)
        [HttpGet("status/{status}")]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetByStatus(string status)
        {
            var results = await _service.GetByStatusAsync(status);
            return Ok(results);
        }
    }
}
