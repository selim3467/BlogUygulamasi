using BlogUygulama.Models.Entities;

namespace BlogUygulama.Services
{
    public interface IUserFollowService : IGenericService<UserFollow>
    {
        void FollowUser(int followerId, int followingId);
        void UnfollowUser(int followerId, int followingId);
        bool IsFollowing(int followerId, int followingId);
        List<User> GetFollowers(int userId);
        List<User> GetFollowings(int userId);
        void ToggleFollow(int followerId, int followedId);

    }
}