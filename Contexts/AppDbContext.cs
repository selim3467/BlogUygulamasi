using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums; // Enum namespace'i
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BlogUygulama.Contexts
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<UserComment> UserComments { get; set; }
        public DbSet<PostSend> PostSends { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BlogPostLike> BlogPostLikes { get; set; }
        public DbSet<UserFollow> UserFollows { get; set; }
        public DbSet<BlogPostLike> blogPostLikes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var item in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(item.ClrType))
                {
                    var parameter = Expression.Parameter(item.ClrType, "e");
                    var property = Expression.Property(parameter, nameof(BaseEntity.EntityStatus));

                    // Status enumundaki Active değeri (örnek: 1)
                    var activeConstant = Expression.Constant(Status.Active);

                    var filter = Expression.Lambda(
                        Expression.Equal(property, activeConstant),
                        parameter);

                    modelBuilder.Entity(item.ClrType).HasQueryFilter(filter);
                }
            }

            // Category -> BlogPost
            modelBuilder.Entity<Category>()
                .HasMany(c => c.BlogPosts)
                .WithOne(bp => bp.Category)
                .HasForeignKey(bp => bp.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ User -> BlogPost (SADECE BU Cascade)
            modelBuilder.Entity<User>()
                .HasMany(u => u.BlogPosts)
                .WithOne(bp => bp.User)
                .HasForeignKey(bp => bp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // BlogPost -> UserComments
            modelBuilder.Entity<BlogPost>()
                .HasMany(bp => bp.UserComments)
                .WithOne(uc => uc.BlogPost)
                .HasForeignKey(uc => uc.BlogPostId)
                .OnDelete(DeleteBehavior.Restrict);

            // User -> UserComments
            modelBuilder.Entity<User>()
                .HasMany(u => u.UserComments)
                .WithOne(uc => uc.User)
                .HasForeignKey(uc => uc.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // PostSend -> User
            modelBuilder.Entity<PostSend>()
                .HasOne(ps => ps.User)
                .WithMany(u => u.PostSends)
                .HasForeignKey(ps => ps.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // PostSend -> BlogPost
            modelBuilder.Entity<PostSend>()
                .HasOne(ps => ps.BlogPost)
                .WithMany(bp => bp.PostSends)
                .HasForeignKey(ps => ps.BlogPostId)
                .OnDelete(DeleteBehavior.Restrict);

            // BlogPostLike → User ilişkisi (Restrict)
            modelBuilder.Entity<BlogPostLike>()
                .HasOne(bl => bl.User)
                .WithMany(u => u.Likes)
                .HasForeignKey(bl => bl.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Kullanıcı silindiğinde beğeniler silinmez, manuel sil

            // BlogPostLike → BlogPost ilişkisi (Restrict)
            modelBuilder.Entity<BlogPostLike>()
                .HasOne(bl => bl.BlogPost)
                .WithMany(bp => bp.Likes)
                .HasForeignKey(bl => bl.BlogPostId)
                .OnDelete(DeleteBehavior.Restrict); // Gönderi silindiğinde beğeniler silinmez, manuel sil

            // UserFollow
            modelBuilder.Entity<UserFollow>().HasKey(x => x.Id);

            modelBuilder.Entity<UserFollow>()
                .HasOne(x => x.Follower)
                .WithMany(x => x.Followings)
                .HasForeignKey(x => x.FollowerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserFollow>()
                .HasOne(x => x.Following)
                .WithMany(x => x.Followers)
                .HasForeignKey(x => x.FollowingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Varsayılan EntityStatus
            modelBuilder.Entity<Category>()
                .Property(c => c.EntityStatus)
                .HasDefaultValue(Status.Active);
        }
    }    
}












































//public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
//{
//}
//public DbSet<User> Users { get; set; }
//public DbSet<Category> Categories { get; set; }
//public DbSet<BlogPost> BlogPosts { get; set; }
//public DbSet<UserComment> UserComments { get; set; }
//public DbSet<PostSend> PostSends { get; set; }
//public DbSet<Admin>Admins { get; set; }
//public DbSet<Author> Authors { get; set; }

//protected override void OnModelCreating(ModelBuilder modelBuilder)
//{
//    base.OnModelCreating(modelBuilder);

//    //bütün modeler geldi
//    foreach (var item in modelBuilder.Model.GetEntityTypes())
//    {
//        //baseEntity'den geliyor kontrol
//        if (typeof(BaseEntity).IsAssignableFrom(item.ClrType)) //silme özelliğini burada yakalıyorum baseEntity ise ben softdelete yapabilirim demek
//        {
//            var parameter = Expression.Parameter(item.ClrType, "e");
//            var filter = Expression.Lambda(
//                Expression.Equal( //paramater eşit mi baseentity statusu ile
//                    Expression.Property(parameter, nameof(BaseEntity.Status)),
//                    Expression.Constant(true)
//                    ), parameter);
//            modelBuilder.Entity(item.ClrType).HasQueryFilter(filter);
//        }
//    }



//    modelBuilder.Entity<Category>()
//        .Property(c => c.Name).IsRequired().HasMaxLength(100);

//    modelBuilder.Entity<BlogPost>()
//        .Property(c => c.Title).IsRequired().HasMaxLength(300);           


//    // Category - BlogPost: 1 e çok ilişki
//    modelBuilder.Entity<Category>()
//        .HasMany(c => c.BlogPosts)
//        .WithOne(bp => bp.Category)
//        .HasForeignKey(bp => bp.CategoryId)
//        .OnDelete(DeleteBehavior.NoAction);

//    // User - BlogPost: 1 e çok ilişki
//    modelBuilder.Entity<User>()
//        .HasMany(u => u.BlogPosts)
//        .WithOne(bp => bp.User)
//        .HasForeignKey(bp => bp.UserId)
//        .OnDelete(DeleteBehavior.Cascade);

//    // BlogPost - UserComment: 1 e çok ilişki
//    modelBuilder.Entity<BlogPost>()
//        .HasMany(bp => bp.UserComments)
//        .WithOne(uc => uc.BlogPost)
//        .HasForeignKey(uc => uc.BlogPostId)
//        .OnDelete(DeleteBehavior.NoAction);

//    // User - UserComment: 1 e çok ilişki
//    modelBuilder.Entity<User>()
//        .HasMany(u => u.UserComments)
//        .WithOne(uc => uc.User)
//        .HasForeignKey(uc => uc.UserId)
//        .OnDelete(DeleteBehavior.NoAction); 

//    //Author - UserComment: 1 e çok ilişki



//    // PostSend ilişkileri
//    modelBuilder.Entity<PostSend>()
//        .HasOne(ps => ps.User)
//        .WithMany(u => u.PostSends)
//        .HasForeignKey(ps => ps.UserId)
//        .OnDelete(DeleteBehavior.NoAction);

//    modelBuilder.Entity<PostSend>()
//        .HasOne(ps => ps.BlogPost)
//        .WithMany(bp => bp.PostSends)
//        .HasForeignKey(ps => ps.BlogPostId)
//        .OnDelete(DeleteBehavior.NoAction);






