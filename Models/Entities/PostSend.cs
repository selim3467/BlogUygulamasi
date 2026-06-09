using System;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Models.Entities
{
    public class PostSend : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public virtual User User { get; set; }

        [Required]
        public int BlogPostId { get; set; }
        [Required]
        public virtual BlogPost BlogPost { get; set; }

        [Required]
        public DateTime SendDate { get; set; }

        public PostSend()
        {
            SendDate = DateTime.UtcNow;
        }
    }
}
