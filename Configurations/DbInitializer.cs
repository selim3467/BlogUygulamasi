using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BlogUygulama.Configurations
{
    public static class DbInitializer
    {
        public static async Task ConfigureSeedData(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!context.Roles.Any())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

                const string adminEmail = "admin@mail.com";
                const string adminPassword = "Admin+123";

                string[] roles = { "Admin", "User", "Editör" };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole<int>(role));
                }

                var user = await userManager.FindByEmailAsync(adminEmail);

                if (user == null)
                {
                    user = new User() { Name = "admin", Email = adminEmail, UserName = adminEmail };
                    var result = await userManager.CreateAsync(user, adminPassword);

                    if (!result.Succeeded)
                    {
                        throw new Exception("Admin Kayıt Edilemedi! Hata: " + string.Join(", ", result.Errors.Select(e => e.Description)));
                    }

                    var roleResult = await userManager.AddToRoleAsync(user, "Admin");

                    if (!roleResult.Succeeded)
                    {
                        throw new Exception("Admin Rolü Eklenemedi! Hata: " + string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    }
                }
            }
        }
    }
}













//using var scope=app.ApplicationServices.CreateScope();
//var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

//if(!context.Roles.Any())
//{
//    var userManager=scope.ServiceProvider.GetRequiredService<UserManager<User>>();
//    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

//    const string adminUser = "admin@mail.com";
//    const string adminPassword = "Admin+123";

//    string[] roles = { "Admin","User","Editör"};
//    foreach( var role in roles )
//    {
//        if(!await roleManager.RoleExistsAsync(role))
//            await roleManager.CreateAsync(new IdentityRole<int>(role));
//    }

//    User user=await userManager.FindByNameAsync(adminUser);
//    if(user is null)
//    {
//        user = new User() { Name = "admin", Email = adminUser, UserName = adminUser };
//        var result = await userManager.CreateAsync(user, adminPassword);

//        if (!result.Succeeded)
//        {
//            throw new Exception("Admin Kayıt Edilemedi!");
//        }

//        var roleResult = await userManager.AddToRoleAsync(user, "Admin");

//        if(!roleResult.Succeeded)
//        {
//            throw new Exception("Admin Rolü Eklenemedi!");
//        }                     


//    }















//if (!context.Categories.Any())
//{
//    var categories = new Category[]
//    {
//new Category { Name = "dünya" },
//new Category { Name = "Araba" },
//new Category { Name = "Yazılım" }
//    };
//    context.Categories.AddRange(categories);
//    context.SaveChanges();
//}

//if (!context.Users.Any())
//{
//    var users = new User[]
//    {
//new User { Image = "default.png", UserName = "sel", Name = "selim", SureName = "Sarı", Email = "sel@hotmail.com" },
//new User { Image = "default.png", UserName = "emre", Name = "Emre", SureName = "Sarı", Email = "emre@hotmail.com" },
//new User { Image = "default.png", UserName = "Qwezoi", Name = "valorant", SureName = "Sarı", Email = "valo@hotmail.com" },
//    };
//    context.Users.AddRange(users);
//    context.SaveChanges();
//}

//if (!context.BlogPosts.Any())
//{
//    var categories = context.Categories.ToList();
//    var users = context.Users.ToList();

//    var blogPosts = new BlogPost[]
//    {
//new BlogPost { Title = "Uçan Araba", Content = "dsfdsfds", UserId = users[0].Id, CategoryId = categories[1].Id },
//new BlogPost { Title = "Dünyaya Neler Oluyor", Content = "dsfdsfds", UserId = users[1].Id, CategoryId = categories[0].Id },
//new BlogPost { Title = "Yapay Zeka Mesleklerinizden Edecek", Content = "dsfdsfds", UserId = users[2].Id, CategoryId = categories[2].Id }
//    };
//    context.BlogPosts.AddRange(blogPosts);
//    context.SaveChanges();
//}

//if (!context.PostSends.Any())
//{
//    var users = context.Users.ToList();
//    var posts = context.BlogPosts.ToList();

//    var postsends = new PostSend[]
//    {
//new PostSend { UserId = users[0].Id, BlogPostId = posts[0].Id, CreateDate = DateTime.Now },
//new PostSend { UserId = users[1].Id, BlogPostId = posts[1].Id, CreateDate = DateTime.Now },
//new PostSend { UserId = users[2].Id, BlogPostId = posts[2].Id, CreateDate = DateTime.Now }
//    };
//    context.PostSends.AddRange(postsends);
//    context.SaveChanges();
//}



