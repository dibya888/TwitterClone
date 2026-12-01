using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class TweetService : ITweetService
    {
        private readonly ITweetRepository _tweetRepository;

        public TweetService(ITweetRepository tweetRepository)
        {
            _tweetRepository = tweetRepository;
        }

        public TweetDto CreateTweet(CreateTweetDto dto)
        {
            var tweet = new Tweet(dto.AuthorId, dto.Content);

            var createdTweet = _tweetRepository.AddTweet(tweet);

            return new TweetDto
            {
                Id = createdTweet.Id,
                AuthorId = createdTweet.AuthorId,
                Content = createdTweet.Content,
                CreatedAt = createdTweet.CreatedAt
            };
        }

        public bool DeleteTweet(Guid id)
        {
            var tweet = _tweetRepository.GetTweetById(id);

            if (tweet == null)
            {
                return false;
            }

            return _tweetRepository.DeleteTweet(tweet);
        }

        public List<TweetDto> GetAllTweets(Guid? userId)
        {
            return _tweetRepository.GetAllTweets()
                .Where(t => userId == null || t.AuthorId == userId)
                .Select(tweet => new TweetDto
                {
                    Id = tweet.Id,
                    AuthorId = tweet.AuthorId,
                    Content = tweet.Content,
                    CreatedAt = tweet.CreatedAt
                })
                .ToList();
        }

        public TweetDto? GetTweetById(Guid id)
        {
            var tweet = _tweetRepository.GetTweetById(id);

            if (tweet == null)
            {
                return null;
            }

            return new TweetDto
            {
                Id = tweet.Id,
                AuthorId = tweet.AuthorId,
                Content = tweet.Content,
                CreatedAt = tweet.CreatedAt
            };
        }

        public TweetDto? UpdateTweet(Guid id, UpdateTweetDto dto)
        {
            var tweet = _tweetRepository.GetTweetById(id);

            if (tweet == null)
            {
                return null;
            }

            tweet.Content = dto.Content;

            var updatedTweet = _tweetRepository.UpdateTweet(tweet);

            return new TweetDto
            {
                Id = updatedTweet.Id,
                AuthorId = updatedTweet.AuthorId,
                Content = updatedTweet.Content,
                CreatedAt = updatedTweet.CreatedAt
            };
        }
    }
}