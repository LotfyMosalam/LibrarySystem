using Library.Application.DTOs.Authors;
using Library.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _svc;

        public AuthorsController(IAuthorService svc)
        {
            _svc = svc;
        }

        
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _svc.GetAllAsync();
            return Ok(authors);
        }


        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var author = await _svc.GetByIdAsync(id);
            if (author == null) return NotFound();
            return Ok(author);
        }


        [HttpPost]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Create([FromBody] CreateAuthorDto dto)
        {
            var result = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAuthorDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var success = await _svc.UpdateAsync(dto);
            if (!success) return NotFound();
            return Ok(new { message = "Author updated successfully" });
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _svc.DeleteAsync(id);
            if (!success) return NotFound();
            return Ok(new { message = "Author deleted successfully" });
        }
    }
}
