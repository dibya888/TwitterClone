using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private List<Comment> _comments = new List<Comment>();

        public Comment AddComment(Comment comment)
        {
            _comments.Add(comment);
            return comment;
        }

        public bool DeleteComment(Comment comment)
        {
            return _comments.Remove(comment);
        }

        public Comment? GetCommentById(Guid id)
        {
            return _comments.SingleOrDefault(c => c.Id == id);
        }

        public List<Comment> GetAllComments()
        {
            return _comments;
        }
    }
}