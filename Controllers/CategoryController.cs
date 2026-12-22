using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.Services;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin,Moderator")]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly AdminNotificationService _notificationService;

        public CategoryController(
            CategoryRepository categoryRepository,
            IMapper mapper,
            INotyfService notyf,
            AdminNotificationService notificationService)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notyf = notyf;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var categoryModels = _mapper.Map<List<CategoryModel>>(categories);
            return View(categoryModels);
        }

        public IActionResult Add()
        {
            return View(new CategoryModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_categoryRepository.Where(s => s.Name == model.Name).Any())
            {
                _notyf.Error("Girilen Kategori Adı Kayıtlıdır!");
                return View(model);
            }

            var category = _mapper.Map<Category>(model);
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);

            await _notificationService.NotifyActivityAsync(
                "info",
                "fa-folder-plus",
                "Yeni Kategori Eklendi",
                $"'{category.Name}' kategorisi oluşturuldu.");

            _notyf.Success("Kategori Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                _notyf.Error("Kategori Bulunamadı!");
                return RedirectToAction("Index");
            }

            var categoryModel = _mapper.Map<CategoryModel>(category);
            return View(categoryModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = await _categoryRepository.GetByIdAsync(model.Id);
            if (category == null)
            {
                _notyf.Error("Kategori Bulunamadı!");
                return RedirectToAction("Index");
            }

            category.Name = model.Name;
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);

            await _notificationService.NotifyActivityAsync(
                "info",
                "fa-edit",
                "Kategori Güncellendi",
                $"'{category.Name}' kategorisi güncellendi.",
                updateStats: false);

            _notyf.Success("Kategori Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                _notyf.Error("Kategori Bulunamadı!");
                return RedirectToAction("Index");
            }

            var categoryModel = _mapper.Map<CategoryModel>(category);
            return View(categoryModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(CategoryModel model)
        {
            var category = await _categoryRepository.GetByIdAsync(model.Id);
            try
            {
                await _categoryRepository.DeleteAsync(model.Id);
                await _notificationService.NotifyActivityAsync(
                    "danger",
                    "fa-trash",
                    "Kategori Silindi",
                    $"'{category?.Name ?? model.Id.ToString()}' kategorisi silindi.");
                _notyf.Success("Kategori Silindi.");
            }
            catch
            {
                _notyf.Error("Bu kategoriye ait sorular bulunduğu için silinemez!");
            }

            return RedirectToAction("Index");
        }
    }
}
