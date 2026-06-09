using BlogUygulama.Areas.Editör.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogUygulama.Areas.Editör.Controllers
{
    [Area("Editör")]
    public class EditorCategoryController : Controller
    {
        
       
      
            private readonly ICategoryService _categoryService;

            public EditorCategoryController(ICategoryService categoryService)
            {
                _categoryService = categoryService;
            }

            public IActionResult Index()
            {
                try
                {
                    var categories = _categoryService.GetAll();
                    return View(categories);
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Kategoriler yüklenemedi!: {ex.Message}";
                    return RedirectToAction("Index");
                }

            }

            [HttpGet]
            [Authorize(Roles = "Admin,Editör")]
            public IActionResult Create()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Create(EditorCategoryCreateDTO model)
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }
                try
                {
                    var us = new Category(model.Name);
                    _categoryService.Add(us);
                    TempData["Success"] = $"{model.Name} adlı içeriğiniz başarılı bir şekilde oluşturuldu!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"İçerik Yüklenemedi! {ex.Message}";
                    return RedirectToAction("Index");
                }
            }

            [HttpGet]
            [Authorize(Roles = "Admin,Editör")]
            public IActionResult Edit(int id)
            {
                try
                {
                    var cat = _categoryService.GetById(id);
                    var catDto = new EditorCategoryEditDTO { Id = cat.Id, Name = cat.Name };
                    return View(catDto);
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Kategori Getirlemedi Hata mesajı:" + ex.Message.ToString();
                    return RedirectToAction("Index");
                }
            }

            [HttpPost]
            public IActionResult Edit(EditorCategoryEditDTO model)
            {
                try
                {
                    var cat = _categoryService.GetById(model.Id);
                    cat.Name = model.Name;
                    _categoryService.Update(cat);
                    TempData["Success"] = $"{model.Name} adlı kategori başarılı bir şekilde güncellendi.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Güncelleme işlemi gerçekleştirilemedi! Hata mesajı: {ex.Message}";
                    return View(model);
                }
            }

        [HttpGet]     
        public IActionResult Delete(int id)
        {
            try
            {
                // Soft delete için statüyü Deleted yap
                var cat = _categoryService.GetById(id);
                cat.EntityStatus = Status.Deleted;
                _categoryService.Update(cat);

                TempData["Success"] = "Kategori başarılı bir şekilde silindi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Silme işlemi gerçekleştirilemedi! Hata mesajı: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Trash() // Silinen veriler (Geçmiş)
        {
            try
            {
                var deletedCats = _categoryService.GetAll(ignore: true)
                                  .Where(x => x.EntityStatus == Status.Deleted);

                if (!deletedCats.Any())
                {
                    TempData["Success"] = "Henüz silinmiş kategori yok";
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
        public IActionResult Restore(int id) // Geçmiş => Geri alma işlemi
        {
            try
            {
                var cat = _categoryService.GetById(id, true); // ignore filtreli, silinmiş kayıt
                cat.EntityStatus = Status.Active; // Geri aktif yap
                _categoryService.Update(cat);
                TempData["Success"] = $"{cat.Name} adlı kategori geri yüklendi";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Kategori geri yüklenemedi! Hata mesajı: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult HardDelete(int id) // Geçmiş => Komple silme işlemi
        {
            try
            {
                _categoryService.Delete(id, softDelete: false); // Gerçekten veritabanından sil
                TempData["Success"] = $"Kategori başarılı bir şekilde silindi.";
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
