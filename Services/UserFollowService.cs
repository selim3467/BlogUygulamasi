using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BlogUygulama.Services
{
    public class UserFollowService : GenericService<UserFollow>, IUserFollowService
    {
        private readonly AppDbContext _context;

        public UserFollowService(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public void FollowUser(int followerId, int followingId)
        {
            bool alreadyFollowing = _context.UserFollows
                .Any(x => x.FollowerId == followerId && x.FollowingId == followingId);

            if (!alreadyFollowing)
            {
                var follow = new UserFollow
                {
                    FollowerId = followerId,
                    FollowingId = followingId
                };

                _context.UserFollows.Add(follow);
                _context.SaveChanges();
            }
        }

        public void UnfollowUser(int followerId, int followingId)
        {
            var follow = _context.UserFollows
                .FirstOrDefault(x => x.FollowerId == followerId && x.FollowingId == followingId);

            if (follow != null)
            {
                _context.UserFollows.Remove(follow);
                _context.SaveChanges();
            }
        }

        public bool IsFollowing(int followerId, int followingId)
        {
            return _context.UserFollows
                .Any(x => x.FollowerId == followerId && x.FollowingId == followingId);
        }

        public List<User> GetFollowers(int userId)
        {
            return _context.UserFollows
                .Where(x => x.FollowingId == userId)
                .Include(x => x.Follower)
                .Select(x => x.Follower)
                .ToList();
        }

        public List<User> GetFollowings(int userId)
        {
            return _context.UserFollows
                .Where(x => x.FollowerId == userId)
                .Include(x => x.Following)
                .Select(x => x.Following)
                .ToList();
        }
        public void ToggleFollow(int followerId, int followedId)
        {
            var existing = _context.UserFollows
                .FirstOrDefault(uf => uf.FollowerId == followerId && uf.FollowingId == followedId);

            if (existing != null)
            {
                _context.UserFollows.Remove(existing);
            }
            else
            {
                var follow = new UserFollow
                {
                    FollowerId = followerId,
                    FollowingId = followedId,
                    EntityStatus = Status.Active,
                    CreateDate = DateTime.Now
                };
                _context.UserFollows.Add(follow);
            }

            _context.SaveChanges();
        }

    }
}