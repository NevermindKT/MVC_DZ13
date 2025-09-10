using Microsoft.AspNetCore.Identity;

namespace MVC_BLOG2.Models
{
    public class User : IdentityUser
    {
        public int PulicationsCount { get; set; }
        public string? Name { get; set; }
    }
}
