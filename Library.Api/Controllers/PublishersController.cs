using Library.Application.DTOs.Publishers;
using Library.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private readonly IPublisherService _svc;

        public PublishersController(IPublisherService svc)
        {
            _svc = svc;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var publishers = await _svc.GetAllAsync();
            return Ok(publishers);
        }

        
        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var publisher = await _svc.GetByIdAsync(id);
            if (publisher == null) return NotFound();
            return Ok(publisher);
        }

        
        [HttpPost]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Create([FromBody] CreatePublisherDto dto)
        {
            var result = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePublisherDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var success = await _svc.UpdateAsync(dto);
            if (!success) return NotFound();
            return Ok(new { message = "Publisher updated successfully" });
        }

        
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _svc.DeleteAsync(id);
            if (!success) return NotFound();
            return Ok(new { message = "Publisher deleted successfully" });
        }
    }
}
