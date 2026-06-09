using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BlogUygulama.Models.Enums; // Eğer Status enum burada ise

namespace BlogUygulama.Models.Entities
{
    public class Category : BaseEntity
    {
        public Category()
        {
        }

        public Category(string name)
        {
            Name = name;
            EntityStatus = Status.Active; // Varsayılan aktif
        }

        [Required(ErrorMessage = "Kategori adı gereklidir.")]
        [MaxLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; }

        // Kategori durumu (aktif, pasif vb.)
        public Status EntityStatus { get; set; } = Status.Active;  // Default Active olabilir

        // Bir kategori birden fazla blog post içerebilir
        public virtual ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();
    }
}
        



        

       
    



