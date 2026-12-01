using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookmarksController : ControllerBase
    {
        private readonly IBookmarkService _bookmarkService;

        public BookmarksController(IBookmarkService bookmarkService)
        {
            _bookmarkService = bookmarkService;
        }

        [HttpGet]
        public IActionResult GetAllBookmarks([FromQuery] Guid? userId)
        {
            return Ok(_bookmarkService.GetAllBookmarks(userId));
        }

        [HttpGet("{id}")]
        public IActionResult GetBookmarkById(Guid id)
        {
            var bookmark = _bookmarkService.GetBookmarkById(id);

            if (bookmark == null)
            {
                return NotFound();
            }

            return Ok(bookmark);
        }

        [HttpPost]
        public IActionResult CreateBookmark([FromBody] CreateBookmarkDto dto)
        {
            var bookmark = _bookmarkService.CreateBookmark(dto);

            return CreatedAtAction(
                nameof(GetBookmarkById),
                new { id = bookmark.Id },
                bookmark);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBookmark(Guid id)
        {
            var deleted = _bookmarkService.DeleteBookmark(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}