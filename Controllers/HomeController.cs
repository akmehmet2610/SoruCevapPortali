using System.Diagnostics;
using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.Services;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly AdminNotificationService _notificationService;

        public HomeController(
            ILogger<HomeController> logger,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            QuestionRepository questionRepository,
            AnswerRepository answerRepository,
            CategoryRepository categoryRepository,
            IMapper mapper,
            INotyfService notyf,
            IFileProvider fileProvider,
            AdminNotificationService notificationService)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search, string sort = "newest")
        {
            var questions = await _questionRepository.GetActiveWithDetailsAsync(categoryId, search, sort);
            var categories = await _categoryRepository.GetActiveWithQuestionCountAsync();

            var allActiveQuestions = await _questionRepository.GetActiveWithDetailsAsync();
            var totalAnswers = await _answerRepository.Where(a => a.IsActive).CountAsync();
            var totalUsers = await _userManager.Users.CountAsync();

            var model = new PortalHomeViewModel
            {
                Questions = _mapper.Map<List<QuestionModel>>(questions),
                Categories = categories,
                SelectedCategoryId = categoryId,
                SearchQuery = search,
                SortBy = sort,
                TotalQuestions = allActiveQuestions.Count,
                TotalAnswers = totalAnswers,
                TotalUsers = totalUsers,
                SolvedQuestions = allActiveQuestions.Count(q => q.Answers != null && q.Answers.Any(a => a.IsAccepted))
            };

            return View(model);
        }

        public async Task<IActionResult> QuestionDetail(int id)
        {
            var question = await _questionRepository.GetByIdWithDetailsAsync(id);
            if (question == null || (!question.IsActive && !User.IsInRole("Admin") && !User.IsInRole("Moderator")))
            {
                _notyf.Error("Soru bulunamadı!");
                return RedirectToAction("Index");
            }

            question.ViewCount++;
            await _questionRepository.UpdateAsync(question);

            var questionModel = _mapper.Map<QuestionModel>(question);
            var answers = question.Answers?
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.IsAccepted)
                .ThenByDescending(a => a.Id)
                .ToList() ?? new List<Answer>();

            ViewBag.Answers = _mapper.Map<List<AnswerModel>>(answers);
            ViewBag.CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            return View(questionModel);
        }

        [Authorize]
        public async Task<IActionResult> AskQuestion()
        {
            await LoadActiveCategoriesAsync();
            return View(new QuestionModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AskQuestion(QuestionModel model)
        {
            ModelState.Remove(nameof(model.UserId));
            if (!ModelState.IsValid)
            {
                await LoadActiveCategoriesAsync();
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var question = new Question
            {
                Title = model.Title.Trim(),
                Content = model.Content.Trim(),
                CategoryId = model.CategoryId,
                UserId = userId,
                IsActive = true,
                ViewCount = 0,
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

            _notyf.Success("Sorunuz başarıyla yayınlandı!");
            return RedirectToAction("QuestionDetail", new { id = question.Id });
        }

        [Authorize]
        public async Task<IActionResult> EditQuestion(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                _notyf.Error("Soru bulunamadı!");
                return RedirectToAction("Index");
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (question.UserId != currentUserId && !User.IsInRole("Admin") && !User.IsInRole("Moderator"))
            {
                return RedirectToAction("AccessDenied");
            }

            await LoadActiveCategoriesAsync();
            var model = _mapper.Map<QuestionModel>(question);
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditQuestion(QuestionModel model)
        {
            ModelState.Remove(nameof(model.UserId));
            if (!ModelState.IsValid)
            {
                await LoadActiveCategoriesAsync();
                return View(model);
            }

            var question = await _questionRepository.GetByIdAsync(model.Id);
            if (question == null)
            {
                _notyf.Error("Soru bulunamadı!");
                return RedirectToAction("Index");
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (question.UserId != currentUserId && !User.IsInRole("Admin") && !User.IsInRole("Moderator"))
            {
                return RedirectToAction("AccessDenied");
            }

            question.Title = model.Title.Trim();
            question.Content = model.Content.Trim();
            question.CategoryId = model.CategoryId;
            question.Updated = DateTime.Now;

            await _questionRepository.UpdateAsync(question);
            await _notificationService.NotifyActivityAsync(
                "info",
                "fa-edit",
                "Soru Güncellendi",
                $"{User.Identity?.Name} sorusunu güncelledi: \"{question.Title}\"",
                updateStats: false);

            _notyf.Success("Sorunuz güncellendi.");
            return RedirectToAction("QuestionDetail", new { id = question.Id });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                _notyf.Error("Soru bulunamadı!");
                return RedirectToAction("Index");
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (question.UserId != currentUserId && !User.IsInRole("Admin") && !User.IsInRole("Moderator"))
            {
                return RedirectToAction("AccessDenied");
            }

            var title = question.Title;
            await _questionRepository.DeleteAsync(id);
            await _notificationService.NotifyActivityAsync(
                "danger",
                "fa-trash",
                "Soru Silindi",
                $"{User.Identity?.Name} şu soruyu sildi: \"{title}\"");

            _notyf.Success("Soru silindi.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddAnswerAjax(int questionId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return Json(new { status = false, message = "Cevap içeriği boş olamaz!" });
            }

            var question = await _questionRepository.GetByIdAsync(questionId);
            if (question == null || !question.IsActive)
            {
                return Json(new { status = false, message = "Soru bulunamadı!" });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var user = await _userManager.FindByIdAsync(userId);

            var answer = new Answer
            {
                QuestionId = questionId,
                Content = content.Trim(),
                UserId = userId,
                IsAccepted = false,
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };

            await _answerRepository.AddAsync(answer);

            await _notificationService.NotifyActivityAsync(
                "success",
                "fa-comment-dots",
                "Yeni Cevap Yazıldı",
                $"{user?.UserName ?? User.Identity?.Name} -> \"{question.Title}\"");

            return Json(new
            {
                status = true,
                message = "Cevabınız eklendi!",
                answer = new
                {
                    id = answer.Id,
                    content = answer.Content,
                    isAccepted = answer.IsAccepted,
                    userName = user?.UserName ?? User.Identity?.Name,
                    userFullName = user?.FullName ?? User.Identity?.Name,
                    userPhotoUrl = user?.PhotoUrl ?? "no-img.png",
                    created = answer.Created.ToString("dd.MM.yyyy HH:mm"),
                    canDelete = true,
                    canAccept = question.UserId == userId || User.IsInRole("Admin") || User.IsInRole("Moderator")
                }
            });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteAnswerAjax(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
            {
                return Json(new { status = false, message = "Cevap bulunamadı!" });
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (answer.UserId != currentUserId && !User.IsInRole("Admin") && !User.IsInRole("Moderator"))
            {
                return Json(new { status = false, message = "Bu cevabı silme yetkiniz yok!" });
            }

            await _answerRepository.DeleteAsync(id);
            await _notificationService.NotifyActivityAsync(
                "danger",
                "fa-trash",
                "Cevap Silindi",
                $"{User.Identity?.Name} #{id} numaralı cevabı sildi.");

            return Json(new { status = true, message = "Cevap silindi." });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AcceptAnswerAjax(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
            {
                return Json(new { status = false, message = "Cevap bulunamadı!" });
            }

            var question = await _questionRepository.GetByIdAsync(answer.QuestionId);
            if (question == null)
            {
                return Json(new { status = false, message = "Soru bulunamadı!" });
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (question.UserId != currentUserId && !User.IsInRole("Admin") && !User.IsInRole("Moderator"))
            {
                return Json(new { status = false, message = "Sadece soruyu soran kişi veya yöneticiler çözüm işaretleyebilir!" });
            }

            answer.IsAccepted = !answer.IsAccepted;
            answer.Updated = DateTime.Now;
            await _answerRepository.UpdateAsync(answer);

            await _notificationService.NotifyActivityAsync(
                "success",
                "fa-check-circle",
                "Çözüm Güncellendi",
                $"{User.Identity?.Name} \"{question.Title}\" sorusunda bir cevabı {(answer.IsAccepted ? "çözüm olarak işaretledi." : "çözüm işaretinden kaldırdı.")}",
                updateStats: false);

            return Json(new
            {
                status = true,
                isAccepted = answer.IsAccepted,
                message = answer.IsAccepted ? "Cevap çözüm olarak işaretlendi!" : "Çözüm işareti kaldırıldı."
            });
        }

        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                ViewBag.LoginError = "Lütfen kullanıcı adı ve parola alanlarını eksiksiz doldurunuz.";
                return View(model);
            }

            var loginInput = model.UserName.Trim();
            var user = await _userManager.FindByNameAsync(loginInput)
                ?? await _userManager.FindByEmailAsync(loginInput);

            if (user == null || !user.IsActive)
            {
                ViewBag.LoginError = "Kullanıcı adı/e-posta veya parola geçersizdir!";
                _notyf.Error("Kullanıcı adı veya parola geçersizdir!");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, lockoutOnFailure: true);
            if (result.IsLockedOut)
            {
                ViewBag.LoginError = "Çok fazla hatalı giriş denemesi! Hesabınız 5 dakika kilitlendi.";
                _notyf.Error("Çok fazla hatalı giriş denemesi! Hesabınız 5 dakika kilitlendi.");
                return View(model);
            }

            if (!result.Succeeded)
            {
                ViewBag.LoginError = "Kullanıcı adı/e-posta veya parola geçersizdir!";
                _notyf.Error("Kullanıcı adı veya parola geçersizdir!");
                return View(model);
            }

            _notyf.Success("Hoş geldiniz, " + user.FullName);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _userManager.FindByNameAsync(model.UserName.Trim()) != null)
            {
                _notyf.Error("Girilen kullanıcı adı zaten kayıtlıdır!");
                return View(model);
            }

            if (await _userManager.FindByEmailAsync(model.Email.Trim()) != null)
            {
                _notyf.Error("Girilen e-posta adresi zaten kayıtlıdır!");
                return View(model);
            }

            var photoUrl = "no-img.png";
            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var userPhotosDir = rootFolder.FirstOrDefault(x => x.Name == "userPhotos")?.PhysicalPath;
                if (!string.IsNullOrEmpty(userPhotosDir))
                {
                    var filename = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoFile.FileName);
                    var photoPath = Path.Combine(userPhotosDir, filename);
                    using var stream = new FileStream(photoPath, FileMode.Create);
                    await model.PhotoFile.CopyToAsync(stream);
                    photoUrl = filename;
                }
            }

            var user = new AppUser
            {
                FullName = model.FullName.Trim(),
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                EmailConfirmed = true,
                PhotoUrl = photoUrl,
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                _notyf.Error("Kayıt oluşturulamadı: " + string.Join(", ", createResult.Errors.Select(e => e.Description)));
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Uye");

            await _notificationService.NotifyActivityAsync(
                "success",
                "fa-user-plus",
                "Yeni Üye Kaydı",
                $"{user.FullName} ({user.UserName}) portala kayıt oldu.");

            _notyf.Success("Üye kaydınız oluşturuldu! Şimdi oturum açabilirsiniz.");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _notyf.Information("Oturumunuz kapatıldı.");
            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task LoadActiveCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
                .ToList();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
