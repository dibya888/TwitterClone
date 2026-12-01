using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface ILikeService
    {
        LikeDto? GetLikeById(Guid id);
        List<LikeDto> GetAllLikes(Guid? userId, Guid? tweetId);
        LikeDto CreateLike(CreateLikeDto dto);
        bool DeleteLike(Guid id);
    }
}