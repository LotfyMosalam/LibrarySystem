using Library.Application.DTOs.Borrowings;
using Library.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Library.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingsController : ControllerBase
    {
        private readonly IBorrowTransactionService _svc;

        public BorrowingsController(IBorrowTransactionService svc)
        {
            _svc = svc;
        }

        
        [HttpGet]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _svc.GetAllAsync();
            return Ok(list);
        }

        
        [HttpGet("active")]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetActive()
        {
            var list = await _svc.GetActiveAsync();
            return Ok(list);
        }

        
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Administrator,Librarian,Staff")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _svc.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        
        [HttpPost("borrow")]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> Borrow([FromBody] CreateBorrowTransactionDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
            var result = await _svc.CreateBorrowAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
        }

        
        [HttpPost("return")]
        [Authorize(Roles = "Administrator,Librarian")]
        public async Task<IActionResult> ReturnBook([FromBody] ReturnBorrowTransactionDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
            var success = await _svc.ReturnBookAsync(dto, userId);
            if (!success) return NotFound("Transaction not found");
            return Ok(new { message = "Book returned successfully" });
        }
    }
}
