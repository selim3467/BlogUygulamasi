using BlogUygulama.Models.Entities;
using BlogUygulama.Models.VMs;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlogUygulama.Components
{
    public class CategoryListViewComponent : ViewComponent
    {
        private readonly ICategoryService _categoryService;

        public CategoryListViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = _categoryService.GetAll().Select(x => new CategoryVM { Id = x.Id, Name = x.Name }).ToList();
            return View(categories);
        }
    }
}
