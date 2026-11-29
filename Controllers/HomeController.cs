using System.Diagnostics;
using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using NETCore.Encrypt.Extensions;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _config;
        private readonly UserRepository _userRepository;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public HomeController(
            ILogger<HomeController> logger,
            IConfiguration config,
            UserRepository userRepository,
            INotyfService notyf,
            IFileProvider fileProvider)
        {
            _logger = logger;
            _config = config;
            _userRepository = userRepository;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index", "Admin");
        }

        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Admin");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var hashedPass = MD5Hash(model.Password);
            var user = _userRepository
                .Where(s => s.UserName == model.UserName && s.Password == hashedPass && s.IsActive)
                .SingleOrDefault();

            if (user == null)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }

            List<Claim> claims = new()
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserName", user.UserName),
                new Claim("PhotoUrl", user.PhotoUrl),
                new Claim("Email", user.Email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var properties = new AuthenticationProperties
            {
                AllowRefresh = true,
                IsPersistent = model.KeepMe
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
            _notyf.Success("Hoş geldiniz, " + user.FullName);

            return RedirectToAction("Index", "Admin");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_userRepository.Where(s => s.UserName == model.UserName).Any())
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }

            if (_userRepository.Where(s => s.Email == model.Email).Any())
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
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

            var user = new User
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Password = MD5Hash(model.Password),
                Email = model.Email,
                PhotoUrl = photoUrl,
                Role = "Uye",
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };

            await _userRepository.AddAsync(user);
            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");

            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public string MD5Hash(string pass)
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt") ?? string.Empty;
            var password = pass + salt;
            return password.MD5();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
