using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class RetweetService : IRetweetService
    {
        private readonly IRetweetRepository _retweetRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITweetRepository _tweetRepository;

        public RetweetService(
            IRetweetRepository retweetRepository,
            IUserRepository userRepository,
            ITweetRepository tweetRepository)
        {
            _retweetRepository = retweetRepository;
            _userRepository = userRepository;
            _tweetRepository = tweetRepository;
        }

        public RetweetDto? CreateRetweet(CreateRetweetDto dto)
        {
            var user = _userRepository.GetUserById(dto.UserId);
            var tweet = _tweetRepository.GetTweetById(dto.TweetId);

            if (user == null || tweet == null)
            {
                return null;
            }

            if (dto.Content == null ||
                dto.Content.Length > Retweet.MaxContentLength)
            {
                return null;
            }

            var retweet = new Retweet(
                dto.UserId,
                dto.TweetId,
                dto.Content);

            var createdRetweet =
                _retweetRepository.AddRetweet(retweet);

            return MapToDto(createdRetweet);
        }

        public List<RetweetDto> GetAllRetweets(
            Guid? userId,
            Guid? tweetId)
        {
            return _retweetRepository.GetAllRetweets()
                .Where(r =>
                    (userId == null || r.UserId == userId) &&
                    (tweetId == null || r.TweetId == tweetId))
                .OrderByDescending(r => r.CreatedAt)
                .Select(MapToDto)
                .ToList();
        }

        public RetweetDto? GetRetweetById(Guid id)
        {
            var retweet =
                _retweetRepository.GetRetweetById(id);

            return retweet == null ? null : MapToDto(retweet);
        }

        public RetweetDto? UpdateRetweet(
            Guid id,
            UpdateRetweetDto dto)
        {
            var retweet =
                _retweetRepository.GetRetweetById(id);

            if (retweet == null)
            {
                return null;
            }

            if (dto.Content == null ||
                dto.Content.Length > Retweet.MaxContentLength)
            {
                return null;
            }

            retweet.UpdateContent(dto.Content);

            var updatedRetweet =
                _retweetRepository.UpdateRetweet(retweet);

            return MapToDto(updatedRetweet);
        }

        public bool DeleteRetweet(Guid id)
        {
            var retweet =
                _retweetRepository.GetRetweetById(id);

            if (retweet == null)
            {
                return false;
            }

            return _retweetRepository.DeleteRetweet(retweet);
        }

        private static RetweetDto MapToDto(Retweet retweet)
        {
            return new RetweetDto
            {
                Id = retweet.Id,
                UserId = retweet.UserId,
                TweetId = retweet.TweetId,
                Content = retweet.Content,
                CreatedAt = retweet.CreatedAt
            };
        }
    }
}