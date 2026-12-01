using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Dtos;

namespace TwitterClone.Api.Controllers
{

    // api/tweets
    [Route("api/[controller]")]
    [ApiController]
    public class TweetsController : ControllerBase
    {
        private readonly ITweetService _tweetService;

        public TweetsController(ITweetService tweetService)
        {
            _tweetService = tweetService;
        }


        // GET /api/tweets?userId={userId}
        [HttpGet]
        public IActionResult GetTweets([FromQuery] Guid? userId)
        {
            var tweets = _tweetService.GetAllTweets(userId);

            return Ok(tweets);
        }

        // GET /api/tweets/{id}
        [HttpGet("{id}")]
        public IActionResult GetTweetById([FromRoute] Guid id)
        {
            var tweet = _tweetService.GetTweetById(id);

            if (tweet == null)
            {
                return NotFound(new { Message = "Tweet not found." });
            }

            return Ok(tweet);
        }

        // POST /api/tweets
        [HttpPost]
        public IActionResult CreateTweet([FromBody] CreateTweetDto createTweetDto)
        {
            var createdTweet = _tweetService.CreateTweet(createTweetDto);

            return Ok(createdTweet);
        }

        // PUT /api/tweets/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateTweet([FromRoute] Guid id, [FromBody] UpdateTweetDto updateTweetDto)
        {
            var updatedTweet = _tweetService.UpdateTweet(id, updateTweetDto);

            if (updatedTweet == null)
            {
                return NotFound(new { Message = "Tweet not found." });
            }

            
            return Ok(updatedTweet);
        }

        // DELETE /api/tweets/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteTweet([FromRoute] Guid id)
        {
            var isDeleted = _tweetService.DeleteTweet(id);

            if (!isDeleted)
            {
                return NotFound(new { Message = "Tweet not found." });
            }

            return Ok(new
            {
                TweetId = id,
                Message = "Tweet deleted successfully.",
            });
        }
    }
}