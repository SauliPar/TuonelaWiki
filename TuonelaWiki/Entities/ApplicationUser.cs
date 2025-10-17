using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TuonelaWiki.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Key]
        public int UserId { get; set; }
        public string DisplayName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
