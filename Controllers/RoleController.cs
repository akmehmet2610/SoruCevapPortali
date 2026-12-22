using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;
using SoruCevapPortali.Services;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly INotyfService _notyf;
        private readonly AdminNotificationService _notificationService;

        public RoleController(
            RoleManager<AppRole> roleManager,
            UserManager<AppUser> userManager,
            INotyfService notyf,
            AdminNotificationService notificationService)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _notyf = notyf;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            var model = new List<RoleModel>();

            foreach (var role in roles)
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
                model.Add(new RoleModel
                {
                    Id = role.Id,
                    Name = role.Name ?? string.Empty,
                    Description = role.Description,
                    Created = role.Created,
                    UserCount = usersInRole.Count
                });
            }

            return View(model);
        }

        public IActionResult Add()
        {
            return View(new RoleModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoleModel model)
        {
            ModelState.Remove(nameof(model.Id));
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var roleName = model.Name.Trim();
            if (await _roleManager.RoleExistsAsync(roleName))
            {
                _notyf.Error("Bu rol adı zaten kayıtlıdır!");
                return View(model);
            }

            var role = new AppRole
            {
                Name = roleName,
                Description = model.Description?.Trim(),
                Created = DateTime.Now
            };

            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                _notyf.Error("Rol eklenirken bir hata oluştu.");
                return View(model);
            }

            await _notificationService.NotifyActivityAsync(
                "info",
                "fa-user-shield",
                "Yeni Rol Eklendi",
                $"'{role.Name}' rolü sisteme eklendi.");

            _notyf.Success("Rol başarıyla eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                _notyf.Error("Rol bulunamadı!");
                return RedirectToAction("Index");
            }

            var model = new RoleModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                Description = role.Description,
                Created = role.Created
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var role = await _roleManager.FindByIdAsync(model.Id);
            if (role == null)
            {
                _notyf.Error("Rol bulunamadı!");
                return RedirectToAction("Index");
            }

            var newName = model.Name.Trim();
            if ((role.Name == "Admin" || role.Name == "Uye") && !string.Equals(role.Name, newName, StringComparison.OrdinalIgnoreCase))
            {
                _notyf.Error("Sistem çekirdek rolleri (Admin, Uye) yeniden adlandırılamaz!");
                model.Name = role.Name ?? string.Empty;
                return View(model);
            }

            if (!string.Equals(role.Name, newName, StringComparison.OrdinalIgnoreCase) && await _roleManager.RoleExistsAsync(newName))
            {
                _notyf.Error("Bu rol adı başka bir rolde kullanılıyor!");
                return View(model);
            }

            role.Name = newName;
            role.Description = model.Description?.Trim();

            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                _notyf.Error("Rol güncellenirken hata oluştu.");
                return View(model);
            }

            await _notificationService.NotifyActivityAsync(
                "info",
                "fa-user-shield",
                "Rol Güncellendi",
                $"'{role.Name}' rol bilgileri güncellendi.",
                updateStats: false);

            _notyf.Success("Rol güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                _notyf.Error("Rol bulunamadı!");
                return RedirectToAction("Index");
            }

            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
            var model = new RoleModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                Description = role.Description,
                UserCount = usersInRole.Count
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id);
            if (role == null)
            {
                _notyf.Error("Rol bulunamadı!");
                return RedirectToAction("Index");
            }

            if (role.Name == "Admin" || role.Name == "Uye")
            {
                _notyf.Error("Sistem çekirdek rolleri (Admin, Uye) silinemez!");
                return RedirectToAction("Index");
            }

            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
            if (usersInRole.Count > 0)
            {
                _notyf.Error($"'{role.Name}' rolüne atanmış {usersInRole.Count} kullanıcı bulunduğu için silinemez!");
                return RedirectToAction("Index");
            }

            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
            {
                _notyf.Error("Rol silinirken bir hata oluştu.");
                return RedirectToAction("Index");
            }

            await _notificationService.NotifyActivityAsync(
                "danger",
                "fa-trash",
                "Rol Silindi",
                $"'{role.Name}' rolü sistemden kaldırıldı.");

            _notyf.Success("Rol silindi.");
            return RedirectToAction("Index");
        }
    }
}
