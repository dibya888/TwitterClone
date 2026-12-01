using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface IFollowService
    {
        FollowDto? GetFollowById(Guid id);
        List<FollowDto> GetAllFollows(Guid? followerId, Guid? followingId);
        List<UserDto> GetFollowers(Guid userId);
        List<UserDto> GetFollowing(Guid userId);
        FollowDto? CreateFollow(CreateFollowDto dto);
        bool DeleteFollow(Guid id);
    }
}