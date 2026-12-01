using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class FollowService : IFollowService
    {
        private readonly IFollowRepository _followRepository;
        private readonly IUserRepository _userRepository;

        public FollowService(
            IFollowRepository followRepository,
            IUserRepository userRepository)
        {
            _followRepository = followRepository;
            _userRepository = userRepository;
        }

        public FollowDto? CreateFollow(CreateFollowDto dto)
        {
            if (dto.FollowerId == dto.FollowingId)
            {
                return null;
            }

            var follower = _userRepository.GetUserById(dto.FollowerId);
            var following = _userRepository.GetUserById(dto.FollowingId);

            if (follower == null || following == null)
            {
                return null;
            }

            var existingFollow = _followRepository.GetAllFollows()
                .FirstOrDefault(f =>
                    f.FollowerId == dto.FollowerId &&
                    f.FollowingId == dto.FollowingId);

            if (existingFollow != null)
            {
                return null;
            }

            var follow = new Follow(dto.FollowerId, dto.FollowingId);
            var createdFollow = _followRepository.AddFollow(follow);

            return MapToDto(createdFollow);
        }

        public bool DeleteFollow(Guid id)
        {
            var follow = _followRepository.GetFollowById(id);

            if (follow == null)
            {
                return false;
            }

            return _followRepository.DeleteFollow(follow);
        }

        public List<FollowDto> GetAllFollows(Guid? followerId, Guid? followingId)
        {
            return _followRepository.GetAllFollows()
                .Where(f =>
                    (followerId == null || f.FollowerId == followerId) &&
                    (followingId == null || f.FollowingId == followingId))
                .Select(MapToDto)
                .ToList();
        }

        public List<UserDto> GetFollowers(Guid userId)
        {
            var followerIds = _followRepository.GetAllFollows()
                .Where(f => f.FollowingId == userId)
                .Select(f => f.FollowerId);

            return _userRepository.GetAllUsers()
                .Where(u => followerIds.Contains(u.Id))
                .Select(MapToUserDto)
                .ToList();
        }

        public List<UserDto> GetFollowing(Guid userId)
        {
            var followingIds = _followRepository.GetAllFollows()
                .Where(f => f.FollowerId == userId)
                .Select(f => f.FollowingId);

            return _userRepository.GetAllUsers()
                .Where(u => followingIds.Contains(u.Id))
                .Select(MapToUserDto)
                .ToList();
        }

        public FollowDto? GetFollowById(Guid id)
        {
            var follow = _followRepository.GetFollowById(id);

            if (follow == null)
            {
                return null;
            }

            return MapToDto(follow);
        }

        private static FollowDto MapToDto(Follow follow)
        {
            return new FollowDto
            {
                Id = follow.Id,
                FollowerId = follow.FollowerId,
                FollowingId = follow.FollowingId,
                CreatedAt = follow.CreatedAt
            };
        }

        private static UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };
        }
    }
}