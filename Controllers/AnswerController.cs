using System.Security.Claims;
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
    public class AnswerController : Controller
    {
        private readonly AnswerRepository _answerRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly IMapper _mapper;
        private readonly AdminNotificationService _notificationService;

        public AnswerController(
            AnswerRepository answerRepository,
            QuestionRepository questionRepository,
            IMapper mapper,
            AdminNotificationService notificationService)
        {
            _answerRepository = answerRepository;
            _questionRepository = questionRepository;
            _mapper = mapper;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index(int? questionId)
        {
            var questions = await _questionRepository.GetAllAsync();
            ViewBag.Questions = questions.Select(q => new SelectListItem
            {
                Text = q.Title,
                Value = q.Id.ToString()
            }).ToList();
            ViewBag.SelectedQuestionId = questionId ?? 0;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> List(int? questionId)
        {
            var answers = await _answerRepository.GetAllWithDetailsAsync(questionId);
            var answerModels = _mapper.Map<List<AnswerModel>>(answers);
            return Json(answerModels);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
            {
                return NotFound();
            }

            var answerModel = _mapper.Map<AnswerModel>(answer);
            return Json(answerModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddUpdate(AnswerModel model)
        {
            var result = new ResultModel();

            if (string.IsNullOrWhiteSpace(model.Content))
            {
                result.Status = false;
                result.Message = "Cevap içeriği boş olamaz!";
                return Json(result);
            }

            if (model.QuestionId <= 0)
            {
                result.Status = false;
                result.Message = "Lütfen bir soru seçiniz!";
                return Json(result);
            }

            if (model.Id == 0)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

                var answer = new Answer
                {
                    Content = model.Content.Trim(),
                    QuestionId = model.QuestionId,
                    IsAccepted = model.IsAccepted,
                    UserId = userId,
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                };

                await _answerRepository.AddAsync(answer);

                var question = await _questionRepository.GetByIdAsync(model.QuestionId);
                await _notificationService.NotifyActivityAsync(
                    "success",
                    "fa-reply",
                    "Yeni Cevap Eklendi",
                    $"{User.Identity?.Name} bir soruya cevap yazdı: \"{question?.Title}\"");

                result.Status = true;
                result.Message = "Cevap Eklendi.";
            }
            else
            {
                var answer = await _answerRepository.GetByIdAsync(model.Id);
                if (answer == null)
                {
                    result.Status = false;
                    result.Message = "Cevap Bulunamadı!";
                    return Json(result);
                }

                answer.Content = model.Content.Trim();
                answer.QuestionId = model.QuestionId;
                answer.IsAccepted = model.IsAccepted;
                answer.Updated = DateTime.Now;

                await _answerRepository.UpdateAsync(answer);
                await _notificationService.NotifyActivityAsync(
                    "info",
                    "fa-edit",
                    "Cevap Güncellendi",
                    $"#{answer.Id} numaralı cevap güncellendi.",
                    updateStats: false);

                result.Status = true;
                result.Message = "Cevap Güncellendi.";
            }

            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var result = new ResultModel();
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
            {
                result.Status = false;
                result.Message = "Cevap Bulunamadı!";
                return Json(result);
            }

            await _answerRepository.DeleteAsync(id);
            await _notificationService.NotifyActivityAsync(
                "danger",
                "fa-trash",
                "Cevap Silindi",
                $"#{id} numaralı cevap yönetici panelinden silindi.");

            result.Status = true;
            result.Message = "Cevap Silindi.";
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleAccepted(int id)
        {
            var result = new ResultModel();
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
            {
                result.Status = false;
                result.Message = "Cevap Bulunamadı!";
                return Json(result);
            }

            answer.IsAccepted = !answer.IsAccepted;
            answer.Updated = DateTime.Now;
            await _answerRepository.UpdateAsync(answer);

            await _notificationService.NotifyActivityAsync(
                "success",
                "fa-check-circle",
                "Çözüm Durumu Değişti",
                $"#{id} numaralı cevap {(answer.IsAccepted ? "kabul edilen cevap olarak işaretlendi." : "kabul işareti kaldırıldı.")}",
                updateStats: false);

            result.Status = true;
            result.Message = answer.IsAccepted ? "Cevap kabul edilen cevap olarak işaretlendi." : "Kabul edilen cevap işareti kaldırıldı.";
            return Json(result);
        }
    }
}
