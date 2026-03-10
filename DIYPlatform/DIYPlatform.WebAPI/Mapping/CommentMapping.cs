using Azure.Identity;
using DIYPlatform.WebAPI.Dtos;
using DIYPlatform.BL.Models;

namespace DIYPlatform.WebAPI.Mapping
{
    public class CommentMapping
    {
        public static IEnumerable<CommentDto> MapToBL(IEnumerable<FriendRequest> Comments) =>
           Comments.Select(x => MapToBL(x));

        public static CommentDto MapToBL(FriendRequest Comment) =>
            new CommentDto
            {
                Id = Comment.Id,
                Content =  Comment.Content,
                Username = Comment.User.Username,
                CreatedAt = Comment.PostedAt

            };
        
    }
}

