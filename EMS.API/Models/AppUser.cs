using System;

namespace EMS.API.Models
{
    public class AppUser
    {
        public int Id { get; set; }
    public string Workspace {get;set;} = Guid.NewGuid().ToString("N");

        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
