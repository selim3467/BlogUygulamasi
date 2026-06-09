using BlogUygulama.Areas.Author.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;  // enum için using
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace BlogUygulama.Areas.Author.Controllers
{
    [Area("Author")]
    public class AuthorCategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public AuthorCategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public IActionResult Index()
        {
            try
            {
                // Durumu Active olan kategorileri getir
                var categories = _categoryService.GetAll()
                    .Where(x => x.EntityStatus == Status.Active)
                    .ToList();

                return View(categories);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Kategoriler yüklenemedi!: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [Authorize("Admin")]
        [HttpPost]
        public IActionResult Create(AuthorCategoryCreateDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var category = new Category(model.Name)
                {
                    EntityStatus = Status.Active
                };

                _categoryService.Add(category);
                TempData["Success"] = $"{model.Name} adlı kategori başarıyla oluşturuldu!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Kategori oluşturulamadı! {ex.Message}";
                return RedirectToAction("Index");
            }
        }
        [Authorize("Admin")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var cat = _categoryService.GetById(id);
                if (cat == null)
                {
                    TempData["Error"] = "Kategori bulunamadı!";
                    return RedirectToAction("Index");
                }

                var catDto = new AuthorCategoryEditDTO
                {
                    Id = cat.Id,
                    Name = cat.Name
                };

                return View(catDto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Kategori getirilemedi! Hata mesajı: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Edit(AuthorCategoryEditDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var cat = _categoryService.GetById(model.Id);
                if (cat == null)
                {
                    TempData["Error"] = "Kategori bulunamadı!";
                    return RedirectToAction("Index");
                }

                cat.Name = model.Name;
                _categoryService.Update(cat);

                TempData["Success"] = $"{model.Name} adlı kategori başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Güncelleme başarısız! Hata mesajı: {ex.Message}";
                return View(model);
            }
        }
        [Authorize("Admin")]
        [HttpGet]
        public IActionResult Delete(int id) // Soft Delete olarak enum Passive yapıyoruz
        {
            try
            {
                var cat = _categoryService.GetById(id);
                if (cat == null)
                {
                    TempData["Error"] = "Kategori bulunamadı!";
                    return RedirectToAction("Index");
                }

                cat.EntityStatus = Status.Passive;
                _categoryService.Update(cat);

                TempData["Success"] = "Kategori başarıyla silindi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Silme başarısız! Hata mesajı: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Trash()
        {
            try
            {
                var deletedCats = _categoryService.GetAll(ignore: true)
                                  .Where(x => x.EntityStatus == Status.Passive)
                                  .ToList();

                if (!deletedCats.Any())
                {
                    TempData["Info"] = "Henüz silinmiş kategori yok.";
                }

                return View(deletedCats);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Silinmiş kategoriler yüklenemedi! Hata mesajı: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Restore(int id)
        {
            try
            {
                var cat = _categoryService.GetById(id, true);
                if (cat == null)
                {
                    TempData["Error"] = "Kategori bulunamadı!";
                    return RedirectToAction("Index");
                }

                cat.EntityStatus = Status.Active;
                _categoryService.Update(cat);

                TempData["Success"] = $"{cat.Name} adlı kategori geri yüklendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Kategori geri yüklenemedi! Hata mesajı: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult HardDelete(int id)
        {
            try
            {
                _categoryService.Delete(id, false);
                TempData["Success"] = $"Kategori kalıcı olarak silindi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Kategori silinemedi! Hata mesajı: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
