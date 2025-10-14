using Library.Application.DTOs;
using Library.Application.DTOs.BookCopy;
using Library.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookCopiesController : ControllerBase
    {
        private readonly IBookCopyService _service;

        public BookCopiesController(IBookCopyService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("book/{bookId}")]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetByBookId(Guid bookId)
        {
            var result = await _service.GetByBookIdAsync(bookId);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Create(CreateBookCopyDto dto)
        {
            var id = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Update(Guid id, UpdateBookCopyDto dto)
        {
            var success = await _service.UpdateAsync(id, dto);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
