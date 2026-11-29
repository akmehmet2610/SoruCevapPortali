using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize]
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public QuestionController(
            QuestionRepository questionRepository,
            CategoryRepository categoryRepository,
            IMapper mapper,
            INotyfService notyf)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories
                .Where(c => c.IsActive)
                .Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
                .ToList();
        }

        public async Task<IActionResult> Index()
        {
            var questions = await _questionRepository.GetAllWithDetailsAsync();
            var questionModels = _mapper.Map<List<QuestionModel>>(questions);
            return View(questionModels);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var question = await _questionRepository.GetByIdWithDetailsAsync(id);
            if (question == null)
            {
                _notyf.Error("Soru Bulunamadı!");
                return RedirectToAction("Index");
            }

            var questionModel = _mapper.Map<QuestionModel>(question);
            ViewBag.Answers = _mapper.Map<List<AnswerModel>>(question.Answers?.OrderByDescending(a => a.IsAccepted).ThenByDescending(a => a.Id).ToList() ?? new List<Answer>());
            return View(questionModel);
        }

        public async Task<IActionResult> Add()
        {
            await LoadCategoriesAsync();
            return View(new QuestionModel());
        }

        [HttpPost]
        public async Task<IActionResult> Add(QuestionModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(model);
            }

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdClaim, out var userId);

            var question = new Question
            {
                Title = model.Title,
                Content = model.Content,
                CategoryId = model.CategoryId,
                UserId = userId > 0 ? userId : 1,
                IsActive = model.IsActive,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };

            await _questionRepository.AddAsync(question);
            _notyf.Success("Soru Eklendi.");

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                _notyf.Error("Soru Bulunamadı!");
                return RedirectToAction("Index");
            }

            await LoadCategoriesAsync();
            var questionModel = _mapper.Map<QuestionModel>(question);
            return View(questionModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(QuestionModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(model);
            }

            var question = await _questionRepository.GetByIdAsync(model.Id);
            if (question == null)
            {
                _notyf.Error("Soru Bulunamadı!");
                return RedirectToAction("Index");
            }

            question.Title = model.Title;
            question.Content = model.Content;
            question.CategoryId = model.CategoryId;
            question.IsActive = model.IsActive;
            question.Updated = DateTime.Now;

            await _questionRepository.UpdateAsync(question);
            _notyf.Success("Soru Güncellendi.");

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var question = await _questionRepository.GetByIdWithDetailsAsync(id);
            if (question == null)
            {
                _notyf.Error("Soru Bulunamadı!");
                return RedirectToAction("Index");
            }

            var questionModel = _mapper.Map<QuestionModel>(question);
            return View(questionModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(QuestionModel model)
        {
            await _questionRepository.DeleteAsync(model.Id);
            _notyf.Success("Soru Silindi.");

            return RedirectToAction("Index");
        }
    }
}
