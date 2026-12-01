using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces
{
    public interface ICommentRepository
    {
        Comment AddComment(Comment comment);
        bool DeleteComment(Comment comment);
        Comment? GetCommentById(Guid id);
        List<Comment> GetAllComments();
    }
}