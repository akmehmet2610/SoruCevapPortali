using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using NETCore.Encrypt.Extensions;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly IConfiguration _config;

        public UserController(
            UserRepository userRepository,
            IMapper mapper,
            INotyfService notyf,
            IFileProvider fileProvider,
            IConfiguration config)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);
            return View(userModels);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(RegisterModel model)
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
            _notyf.Success("Üye Kaydı Yapılmıştır.");

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (model.Role == "Uye" && user.Role == "Admin")
            {
                if (_userRepository.Where(s => s.Role == "Admin").Count() < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return View(model);
                }
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Role = model.Role;
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;

            await _userRepository.UpdateAsync(user);
            _notyf.Success("Kullanıcı Güncellendi.");

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (user.Role == "Admin" && _userRepository.Where(s => s.Role == "Admin").Count() < 2)
            {
                _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                return View(model);
            }

            try
            {
                await _userRepository.DeleteAsync(model.Id);
                _notyf.Success("Kullanıcı Silindi.");
            }
            catch
            {
                _notyf.Error("Bu kullanıcıya ait soru veya cevaplar bulunduğu için silinemez!");
            }

            return RedirectToAction("Index");
        }

        public string MD5Hash(string pass)
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt") ?? string.Empty;
            var password = pass + salt;
            return password.MD5();
        }
    }
}
