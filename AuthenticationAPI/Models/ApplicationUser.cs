using Microsoft.AspNetCore.Identity;
using System.Xml;

namespace AuthenticationAPI.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }=DateTime.Now;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiration { get; set; }

    }
}
