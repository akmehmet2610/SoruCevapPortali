using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.Services;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin,Moderator")]
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly AdminNotificationService _notificationService;

        public QuestionController(
            QuestionRepository questionRepository,
            CategoryRepository categoryRepository,
            IMapper mapper,
            INotyfService notyf,
            AdminNotificationService notificationService)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notyf = notyf;
            _notificationService = notificationService;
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(QuestionModel model)
        {
            ModelState.Remove(nameof(model.UserId));
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var question = new Question
            {
                Title = model.Title.Trim(),
                Content = model.Content.Trim(),
                CategoryId = model.CategoryId,
                UserId = userId,
                IsActive = model.IsActive,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };

            await _questionRepository.AddAsync(question);

            var createdQuestion = await _questionRepository.GetByIdWithDetailsAsync(question.Id);
            if (createdQuestion != null)
            {
                var qModel = _mapper.Map<QuestionModel>(createdQuestion);
                await _notificationService.NotifyNewQuestionAsync(qModel);
            }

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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(QuestionModel model)
        {
            ModelState.Remove(nameof(model.UserId));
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

            question.Title = model.Title.Trim();
            question.Content = model.Content.Trim();
            question.CategoryId = model.CategoryId;
            question.IsActive = model.IsActive;
            question.Updated = DateTime.Now;

            await _questionRepository.UpdateAsync(question);
            await _notificationService.NotifyActivityAsync(
                "info",
                "fa-edit",
                "Soru Güncellendi",
                $"\"{question.Title}\" başlıklı soru güncellendi.",
                updateStats: false);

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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(QuestionModel model)
        {
            var question = await _questionRepository.GetByIdAsync(model.Id);
            await _questionRepository.DeleteAsync(model.Id);

            await _notificationService.NotifyActivityAsync(
                "danger",
                "fa-trash",
                "Soru Silindi",
                $"\"{question?.Title ?? model.Id.ToString()}\" başlıklı soru silindi.");

            _notyf.Success("Soru Silindi.");
            return RedirectToAction("Index");
        }
    }
}
