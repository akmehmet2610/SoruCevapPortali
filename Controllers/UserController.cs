using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using SoruCevapPortali.Models;
using SoruCevapPortali.Services;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly AdminNotificationService _notificationService;

        public UserController(
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            INotyfService notyf,
            IFileProvider fileProvider,
            AdminNotificationService notificationService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderByDescending(u => u.Created).ToListAsync();
            var userModels = new List<UserModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userModels.Add(new UserModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    PhotoUrl = user.PhotoUrl,
                    IsActive = user.IsActive,
                    Created = user.Created,
                    Roles = roles.ToList()
                });
            }

            return View(userModels);
        }

        public async Task<IActionResult> Add()
        {
            ViewBag.Roles = await _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name!).ToListAsync();
            return View(new RegisterModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RegisterModel model, string? selectedRole)
        {
            ViewBag.Roles = await _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name!).ToListAsync();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _userManager.FindByNameAsync(model.UserName) != null)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }

            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            var photoUrl = await SavePhotoAsync(model.PhotoFile);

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
                _notyf.Error("Kullanıcı oluşturulamadı: " + string.Join(", ", createResult.Errors.Select(e => e.Description)));
                return View(model);
            }

            var roleToAssign = !string.IsNullOrWhiteSpace(selectedRole) && await _roleManager.RoleExistsAsync(selectedRole)
                ? selectedRole
                : "Uye";
            await _userManager.AddToRoleAsync(user, roleToAssign);

            await _notificationService.NotifyActivityAsync(
                "success",
                "fa-user-plus",
                "Yeni Kullanıcı Eklendi",
                $"{user.FullName} ({user.UserName}) - Rol: {roleToAssign}");

            _notyf.Success("Kullanıcı kaydı oluşturuldu.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userModel = new UserModel
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                IsActive = user.IsActive,
                PhotoUrl = user.PhotoUrl,
                Created = user.Created,
                Roles = roles.ToList()
            };

            return View(userModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserModel model)
        {
            ModelState.Remove(nameof(model.UserName));
            ModelState.Remove(nameof(model.PhotoUrl));
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (!model.IsActive && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count(a => a.IsActive) <= 1)
                {
                    _notyf.Error("Sistemde en az bir aktif yönetici bulunmalıdır!");
                    return View(model);
                }
            }

            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim();
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;

            if (model.PhotoFile != null)
            {
                user.PhotoUrl = await SavePhotoAsync(model.PhotoFile);
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _notyf.Error("Güncelleme başarısız: " + string.Join(", ", result.Errors.Select(e => e.Description)));
                return View(model);
            }

            await _notificationService.NotifyActivityAsync(
                "info",
                "fa-user-edit",
                "Kullanıcı Güncellendi",
                $"{user.FullName} ({user.UserName}) bilgileri güncellendi.",
                updateStats: false);

            _notyf.Success("Kullanıcı güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> AssignRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            var allRoles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new UserRoleAssignModel
            {
                UserId = user.Id,
                UserName = user.UserName ?? string.Empty,
                FullName = user.FullName,
                Roles = allRoles.Select(r => new RoleAssignItem
                {
                    RoleId = r.Id,
                    RoleName = r.Name ?? string.Empty,
                    Description = r.Description,
                    IsAssigned = userRoles.Contains(r.Name ?? string.Empty)
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(UserRoleAssignModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            var selectedRoles = model.Roles.Where(r => r.IsAssigned).Select(r => r.RoleName).ToList();
            if (!selectedRoles.Any())
            {
                _notyf.Error("Kullanıcıya en az bir rol atanmalıdır!");
                return View(model);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Contains("Admin") && !selectedRoles.Contains("Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count < 2)
                {
                    _notyf.Error("Sistemde en az bir Admin kullanıcı bulunması gerekir!");
                    return View(model);
                }
            }

            var toRemove = currentRoles.Except(selectedRoles).ToList();
            var toAdd = selectedRoles.Except(currentRoles).ToList();

            if (toRemove.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, toRemove);
            }
            if (toAdd.Any())
            {
                await _userManager.AddToRolesAsync(user, toAdd);
            }

            await _notificationService.NotifyActivityAsync(
                "info",
                "fa-user-shield",
                "Kullanıcı Rolleri Güncellendi",
                $"{user.UserName} -> [{string.Join(", ", selectedRoles)}]",
                updateStats: false);

            _notyf.Success("Kullanıcı rolleri başarıyla güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userModel = new UserModel
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList()
            };

            return View(userModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count < 2)
                {
                    _notyf.Error("Sistemde en az bir adet yönetici üye olması gerekir!");
                    return RedirectToAction("Index");
                }
            }

            try
            {
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    await _notificationService.NotifyActivityAsync(
                        "danger",
                        "fa-user-minus",
                        "Kullanıcı Silindi",
                        $"{user.FullName} ({user.UserName}) silindi.");
                    _notyf.Success("Kullanıcı silindi.");
                }
                else
                {
                    _notyf.Error("Kullanıcı silinemedi.");
                }
            }
            catch
            {
                _notyf.Error("Bu kullanıcıya ait soru veya cevaplar bulunduğu için silinemez!");
            }

            return RedirectToAction("Index");
        }

        private async Task<string> SavePhotoAsync(IFormFile? photoFile)
        {
            if (photoFile == null || photoFile.Length == 0)
            {
                return "no-img.png";
            }

            var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
            var userPhotosDir = rootFolder.FirstOrDefault(x => x.Name == "userPhotos")?.PhysicalPath;
            if (string.IsNullOrEmpty(userPhotosDir))
            {
                return "no-img.png";
            }

            var filename = Guid.NewGuid().ToString() + Path.GetExtension(photoFile.FileName);
            var photoPath = Path.Combine(userPhotosDir, filename);
            using var stream = new FileStream(photoPath, FileMode.Create);
            await photoFile.CopyToAsync(stream);
            return filename;
        }
    }
}
