using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories
{
    public class FollowRepository : IFollowRepository
    {
        private List<Follow> _follows = new List<Follow>();

        public Follow AddFollow(Follow follow)
        {
            _follows.Add(follow);
            return follow;
        }

        public bool DeleteFollow(Follow follow)
        {
            return _follows.Remove(follow);
        }

        public Follow? GetFollowById(Guid id)
        {
            return _follows.SingleOrDefault(f => f.Id == id);
        }

        public List<Follow> GetAllFollows()
        {
            return _follows;
        }
    }
}