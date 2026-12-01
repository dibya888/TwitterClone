using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class LikeService : ILikeService
    {
        private readonly ILikeRepository _likeRepository;

        public LikeService(ILikeRepository likeRepository)
        {
            _likeRepository = likeRepository;
        }

        public LikeDto CreateLike(CreateLikeDto dto)
        {
            var like = new Like(dto.UserId, dto.TweetId);

            var createdLike = _likeRepository.AddLike(like);

            return new LikeDto
            {
                Id = createdLike.Id,
                UserId = createdLike.UserId,
                TweetId = createdLike.TweetId,
                CreatedAt = createdLike.CreatedAt
            };
        }

        public bool DeleteLike(Guid id)
        {
            var like = _likeRepository.GetLikeById(id);

            if (like == null)
            {
                return false;
            }

            return _likeRepository.DeleteLike(like);
        }

        public List<LikeDto> GetAllLikes(Guid? userId, Guid? tweetId)
        {
            return _likeRepository.GetAllLikes()
                .Where(l =>
                    (userId == null || l.UserId == userId) &&
                    (tweetId == null || l.TweetId == tweetId))
                .Select(like => new LikeDto
                {
                    Id = like.Id,
                    UserId = like.UserId,
                    TweetId = like.TweetId,
                    CreatedAt = like.CreatedAt
                })
                .ToList();
        }

        public LikeDto? GetLikeById(Guid id)
        {
            var like = _likeRepository.GetLikeById(id);

            if (like == null)
            {
                return null;
            }

            return new LikeDto
            {
                Id = like.Id,
                UserId = like.UserId,
                TweetId = like.TweetId,
                CreatedAt = like.CreatedAt
            };
        }
    }
}