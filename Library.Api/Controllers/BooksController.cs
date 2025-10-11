using Library.Application.DTOs.Books;
using Library.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _svc;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService svc, ILogger<BooksController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var books = await _svc.GetAllAsync();
            return Ok(books);
        }


        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _svc.GetByIdAsync(id);
            if (book == null) return NotFound();
            return Ok(book);
        }


        [HttpPost]
        [Authorize(Roles = "Librarian,Administrator")]
        public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
        {
            var result = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Librarian,Administrator")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var ok = await _svc.UpdateAsync(dto);
            if (!ok) return NotFound();
            return NoContent();
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _svc.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }


        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] string? title, [FromQuery] string? author, [FromQuery] string? category)
        {
            var list = await _svc.SearchAsync(title, author, category);
            return Ok(list);
        }


        [HttpGet("status/{status}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByStatus(string status)
        {
            var list = await _svc.GetByStatusAsync(status);
            return Ok(list);
        }
    }
}
