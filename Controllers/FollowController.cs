using System.Security.Claims;
using BlogUygulama.Models.Entities;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class FollowController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly IUserFollowService _followService;

    public FollowController(UserManager<User> userManager, IUserFollowService followService)
    {
        _userManager = userManager;
        _followService = followService;
    }

    [HttpPost]
    public async Task<IActionResult> Follow(int userId)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        _followService.FollowUser(currentUser.Id, userId);
        return RedirectToAction("Profile", "User", new { id = userId });
    }

    [HttpPost]
    public async Task<IActionResult> Unfollow(int userId)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        _followService.UnfollowUser(currentUser.Id, userId);
        return RedirectToAction("Profile", "User", new { id = userId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleFollow(int followedId)
    {
        if (!User.Identity.IsAuthenticated)
        {
            TempData["Error"] = "Öncelikle giriş yapmalısınız.";
            return RedirectToAction("Index", "Home");
        }

        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdString, out int userId))
        {
            TempData["Error"] = "Geçersiz kullanıcı bilgisi.";
            return RedirectToAction("Index", "Home");
        }

        if (userId == followedId)
        {
            TempData["Error"] = "Kendini takip edemezsin!";
            return RedirectToAction("Index", "Home");
        }

        try
        {
            _followService.ToggleFollow(userId, followedId);
            TempData["Success"] = "İşlem başarıyla gerçekleşti.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Takip işlemi başarısız: {ex.Message}";
        }

        return RedirectToAction("Index", "Home");
    }
}