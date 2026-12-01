using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface IRetweetService
    {
        RetweetDto? GetRetweetById(Guid id);

        List<RetweetDto> GetAllRetweets(
            Guid? userId,
            Guid? tweetId);

        RetweetDto? CreateRetweet(CreateRetweetDto dto);

        RetweetDto? UpdateRetweet(
            Guid id,
            UpdateRetweetDto dto);

        bool DeleteRetweet(Guid id);
    }
}