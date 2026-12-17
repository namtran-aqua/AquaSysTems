using AquaSolution.Server.Services.Administration.PageManagement;
using AquaSolution.Shared.Pages;
using Microsoft.AspNetCore.Mvc;

namespace AquaSolution.Server.Controllers.Administration.Pages
{
    [ApiController]
    [Route("api/[controller]")]
    public class PageController : ControllerBase
    {
        private readonly IPageService _pageService;

        public PageController(IPageService pageService)
        {
            _pageService = pageService;
        }

        [HttpGet("GetPageIdByUrl/{url}")]
        public async Task<IActionResult> GetPageByURL(string url)
        {
            var result = await _pageService.GetPageByURL(url);
            return Ok(result);
        }
        [HttpGet("GetPageByMenuId/{menuId}")]
        public async Task<IActionResult> GetPageByMenuId(Guid menuId)
        {
            var result = await _pageService.GetPagesByMenu(menuId);
            return Ok(result);
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateMenu([FromBody] HandlePageDto handlePageDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _pageService.CreatedPage(handlePageDto);
            if (result)
                return Ok(new { success = true, message = "Page created successfully." });

            return StatusCode(500, new { success = false, message = "Failed to create Page." });
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePage([FromBody] HandlePageDto handlePageDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _pageService.UpdatePage(handlePageDto);
            if (result)
                return Ok(new { success = true, message = "Page updated successfully." });

            return NotFound(new { success = false, message = "Page not found." });
        }

        [HttpPut("toggle-active/{id:guid}")]
        public async Task<IActionResult> TogglePageActive(Guid id, [FromQuery] bool isActive)
        {
            var result = await _pageService.TogglePageActive(id, isActive);
            if (result)
                return Ok(new { success = true, message = isActive ? "Page shown." : "Page hidden." });

            return NotFound(new { success = false, message = "Page not found." });
        }
        [HttpGet("get-all-pages")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _pageService.GetAllPage();
            return Ok(result);
        }
    }

}
