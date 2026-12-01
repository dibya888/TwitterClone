using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetweetsController : ControllerBase
    {
        private readonly IRetweetService _retweetService;

        public RetweetsController(IRetweetService retweetService)
        {
            _retweetService = retweetService;
        }

        [HttpGet]
        public IActionResult GetRetweets(
            [FromQuery] Guid? userId,
            [FromQuery] Guid? tweetId)
        {
            return Ok(
                _retweetService.GetAllRetweets(userId, tweetId));
        }

        [HttpGet("{id}")]
        public IActionResult GetRetweetById(Guid id)
        {
            var retweet = _retweetService.GetRetweetById(id);

            if (retweet == null)
            {
                return NotFound();
            }

            return Ok(retweet);
        }

        [HttpPost]
        public IActionResult CreateRetweet(
            [FromBody] CreateRetweetDto dto)
        {
            var retweet = _retweetService.CreateRetweet(dto);

            if (retweet == null)
            {
                return BadRequest("Invalid retweet request.");
            }

            return CreatedAtAction(
                nameof(GetRetweetById),
                new { id = retweet.Id },
                retweet);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRetweet(
            Guid id,
            [FromBody] UpdateRetweetDto dto)
        {
            var retweet = _retweetService.UpdateRetweet(id, dto);

            if (retweet == null)
            {
                return BadRequest("Invalid retweet request or retweet not found.");
            }

            return Ok(retweet);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRetweet(Guid id)
        {
            var deleted = _retweetService.DeleteRetweet(id);

            if (!deleted)
            {
                return NotFound();
            }

            return Ok(new
            {
                RetweetId = id,
                Message = "Retweet removed successfully."
            });
        }
    }
}