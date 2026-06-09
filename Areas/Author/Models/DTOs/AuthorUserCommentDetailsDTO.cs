using BlogUygulama.Models.Enums;
namespace BlogUygulama.Areas.Author.Models.DTOs;

public class AuthorUserCommentDetailsDTO
{
    public int Id { get; set; }
    public string Comment { get; set; }
    public int BlogPostId { get; set; }
    public string BlogPostTitle { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; }
    public DateTime CreateDate { get; set; }
    public CommentStatus Status { get; set; }
}
