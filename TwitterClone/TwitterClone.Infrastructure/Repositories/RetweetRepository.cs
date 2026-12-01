using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories
{
    public class RetweetRepository : IRetweetRepository
    {
        private List<Retweet> _retweets = new List<Retweet>();

        public Retweet AddRetweet(Retweet retweet)
        {
            _retweets.Add(retweet);
            return retweet;
        }

        public Retweet UpdateRetweet(Retweet retweet)
        {
            var existingRetweet = GetRetweetById(retweet.Id);

            if (existingRetweet != null)
            {
                _retweets.Remove(existingRetweet);
                _retweets.Add(retweet);
            }

            return retweet;
        }

        public bool DeleteRetweet(Retweet retweet)
        {
            return _retweets.Remove(retweet);
        }

        public Retweet? GetRetweetById(Guid id)
        {
            return _retweets.SingleOrDefault(r => r.Id == id);
        }

        public List<Retweet> GetAllRetweets()
        {
            return _retweets;
        }
    }
}