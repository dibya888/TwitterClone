using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories
{
    public class LikeRepository : ILikeRepository
    {
        private List<Like> _likes { get; set; } = new List<Like>();

        public Like AddLike(Like like)
        {
            _likes.Add(like);
            return like;
        }

        public bool DeleteLike(Like like)
        {
            return _likes.Remove(like);
        }

        public Like? GetLikeById(Guid id)
        {
            return _likes.SingleOrDefault(l => l.Id == id);
        }

        public List<Like> GetAllLikes()
        {
            return _likes;
        }
    }
}