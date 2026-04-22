using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Domain.Entities
{
    public class User
    {
        public Guid Id { get; init; }
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public List<RefreshToken> RefreshTokens { get; private set; } = [];

        public string? ResetPasswordToken { get; private set; }
        public DateTime? ResetPasswordTokenExpiry { get; private set; }

        private User() { }

        public static User Create(string email, string passwordHash)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = passwordHash
            };
        }

        public void GenerateResetToken(string token, DateTime expiry)
        {
            ResetPasswordToken = token;
            ResetPasswordTokenExpiry = expiry;
        }

        public void ClearResetToken()
        {
            ResetPasswordToken = null;
            ResetPasswordTokenExpiry = null;
        }

        public void UpdatePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
            {
                throw new ArgumentException("Хэш пароля не может быть пустым.");
            }

            PasswordHash = newPasswordHash;

            ClearResetToken();
        }
    }
}
