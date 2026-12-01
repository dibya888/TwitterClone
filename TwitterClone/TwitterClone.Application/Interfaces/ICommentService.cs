using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface ICommentService
    {
        CommentDto? GetCommentById(Guid id);
        List<CommentDto> GetAllComments();
        CommentDto? CreateComment(CreateCommentDto dto);
        bool DeleteComment(Guid id);
    }
}