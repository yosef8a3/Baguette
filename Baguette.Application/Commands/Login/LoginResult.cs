using Baguette.Domain.Enums;

namespace Baguette.Application.Commands.Login
{
    public class LoginResult
    {
        public string Token { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }
}
