using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public ProfileController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            QuestionRepository questionRepository,
            AnswerRepository answerRepository,
            IMapper mapper,
            INotyfService notyf,
            IFileProvider fileProvider)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var questions = await _questionRepository.GetByUserIdWithDetailsAsync(userId);
            var answers = await _answerRepository.GetByUserIdWithDetailsAsync(userId);

            var model = new ProfileViewModel
            {
                User = new UserModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    PhotoUrl = user.PhotoUrl,
                    IsActive = user.IsActive,
                    Created = user.Created,
                    Roles = roles.ToList()
                },
                Questions = _mapper.Map<List<QuestionModel>>(questions),
                Answers = _mapper.Map<List<AnswerModel>>(answers),
                AcceptedAnswerCount = answers.Count(a => a.IsAccepted)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UserModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (string.IsNullOrWhiteSpace(model.FullName) || string.IsNullOrWhiteSpace(model.Email))
            {
                _notyf.Error("Ad Soyad ve E-Posta alanları boş bırakılamaz!");
                return RedirectToAction("Index");
            }

            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim();
            user.Updated = DateTime.Now;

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
                    user.PhotoUrl = filename;
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                _notyf.Success("Profil bilgileriniz güncellendi.");
            }
            else
            {
                _notyf.Error("Güncelleme başarısız: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                _notyf.Error("Lütfen parola alanlarını eksiksiz ve doğru giriniz.");
                return RedirectToAction("Index");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                _notyf.Success("Parolanız başarıyla değiştirildi.");
            }
            else
            {
                _notyf.Error("Parola değiştirilemedi: Mevcut parolanızı kontrol ediniz.");
            }

            return RedirectToAction("Index");
        }
    }
}
