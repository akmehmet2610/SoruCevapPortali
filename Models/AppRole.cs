using Microsoft.AspNetCore.Identity;

namespace SoruCevapPortali.Models
{
    public class AppRole : IdentityRole
    {
        public string? Description { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;
    }
}
