using Library.Application.DTOs.Search;
using Library.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        [HttpPost("advanced")]
        [AllowAnonymous]
        public async Task<IActionResult> AdvancedSearch([FromBody] SearchRequestDto request)
        {
            var results = await _searchService.AdvancedSearchAsync(request);
            return Ok(results);
        }
    }
}
