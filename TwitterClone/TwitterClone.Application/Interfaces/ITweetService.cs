using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface ITweetService
    {
        TweetDto? GetTweetById(Guid id);
        List<TweetDto> GetAllTweets(Guid? userId);
        TweetDto CreateTweet(CreateTweetDto dto);
        TweetDto? UpdateTweet(Guid id, UpdateTweetDto dto);
        bool DeleteTweet(Guid id);
    }
}
