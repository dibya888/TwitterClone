using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class BookmarkService : IBookmarkService
    {
        private readonly IBookmarkRepository _bookmarkRepository;

        public BookmarkService(IBookmarkRepository bookmarkRepository)
        {
            _bookmarkRepository = bookmarkRepository;
        }

        public BookmarkDto CreateBookmark(CreateBookmarkDto dto)
        {
            var bookmark = new Bookmark(dto.UserId, dto.TweetId);

            var createdBookmark = _bookmarkRepository.AddBookmark(bookmark);

            return new BookmarkDto
            {
                Id = createdBookmark.Id,
                UserId = createdBookmark.UserId,
                TweetId = createdBookmark.TweetId,
                CreatedAt = createdBookmark.CreatedAt
            };
        }

        public bool DeleteBookmark(Guid id)
        {
            var bookmark = _bookmarkRepository.GetBookmarkById(id);

            if (bookmark == null)
            {
                return false;
            }

            return _bookmarkRepository.DeleteBookmark(bookmark);
        }

        public List<BookmarkDto> GetAllBookmarks(Guid? userId)
        {
            return _bookmarkRepository.GetAllBookmarks()
                .Where(b => userId == null || b.UserId == userId)
                .Select(bookmark => new BookmarkDto
                {
                    Id = bookmark.Id,
                    UserId = bookmark.UserId,
                    TweetId = bookmark.TweetId,
                    CreatedAt = bookmark.CreatedAt
                })
                .ToList();
        }

        public BookmarkDto? GetBookmarkById(Guid id)
        {
            var bookmark = _bookmarkRepository.GetBookmarkById(id);

            if (bookmark == null)
            {
                return null;
            }

            return new BookmarkDto
            {
                Id = bookmark.Id,
                UserId = bookmark.UserId,
                TweetId = bookmark.TweetId,
                CreatedAt = bookmark.CreatedAt
            };
        }
    }
}