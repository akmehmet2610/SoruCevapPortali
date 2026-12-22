using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class RoleModel
    {
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol adı giriniz!")]
        [StringLength(50, ErrorMessage = "Rol adı en fazla 50 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
        public string? Description { get; set; }

        public int UserCount { get; set; }
        public DateTime Created { get; set; }
    }

    public class UserRoleAssignModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public List<RoleAssignItem> Roles { get; set; } = new();
    }

    public class RoleAssignItem
    {
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsAssigned { get; set; }
    }
}
