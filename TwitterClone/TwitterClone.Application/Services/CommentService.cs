using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITweetRepository _tweetRepository;

        public CommentService(
            ICommentRepository commentRepository,
            IUserRepository userRepository,
            ITweetRepository tweetRepository)
        {
            _commentRepository = commentRepository;
            _userRepository = userRepository;
            _tweetRepository = tweetRepository;
        }

        public CommentDto? CreateComment(CreateCommentDto dto)
        {
            var user = _userRepository.GetUserById(dto.AuthorId);
            var tweet = _tweetRepository.GetTweetById(dto.TweetId);

            if (user == null || tweet == null ||
                string.IsNullOrWhiteSpace(dto.Content))
            {
                return null;
            }

            var comment = new Comment(
                dto.AuthorId,
                dto.TweetId,
                dto.Content);

            var createdComment =
                _commentRepository.AddComment(comment);

            return MapToDto(createdComment);
        }

        public List<CommentDto> GetAllComments()
        {
            return _commentRepository.GetAllComments()
                .OrderByDescending(c => c.CreatedAt)
                .Select(MapToDto)
                .ToList();
        }

        public CommentDto? GetCommentById(Guid id)
        {
            var comment = _commentRepository.GetCommentById(id);

            return comment == null ? null : MapToDto(comment);
        }

        public bool DeleteComment(Guid id)
        {
            var comment = _commentRepository.GetCommentById(id);

            if (comment == null)
            {
                return false;
            }

            return _commentRepository.DeleteComment(comment);
        }

        private static CommentDto MapToDto(Comment comment)
        {
            return new CommentDto
            {
                Id = comment.Id,
                AuthorId = comment.AuthorId,
                TweetId = comment.TweetId,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt
            };
        }
    }
}