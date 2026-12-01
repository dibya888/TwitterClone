using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories
{
    public class BookmarkRepository : IBookmarkRepository
    {
        private List<Bookmark> _bookmarks { get; set; } = new List<Bookmark>();

        public Bookmark AddBookmark(Bookmark bookmark)
        {
            _bookmarks.Add(bookmark);
            return bookmark;
        }

        public bool DeleteBookmark(Bookmark bookmark)
        {
            return _bookmarks.Remove(bookmark);
        }

        public Bookmark? GetBookmarkById(Guid id)
        {
            return _bookmarks.SingleOrDefault(b => b.Id == id);
        }

        public List<Bookmark> GetAllBookmarks()
        {
            return _bookmarks;
        }
    }
}