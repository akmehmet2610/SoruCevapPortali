using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public CategoryController(CategoryRepository categoryRepository, IMapper mapper, INotyfService notyf)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notyf = notyf;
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
        public async Task<IActionResult> Delete(CategoryModel model)
        {
            try
            {
                await _categoryRepository.DeleteAsync(model.Id);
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
