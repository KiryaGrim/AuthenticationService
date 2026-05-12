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
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string Role { get; private set; } = string.Empty;
        public bool IsEmailConfirmed { get; private set; } = false;

        public string? ConfirmationToken { get; private set; }
        public DateTime? ConfirmationTokenExpiry { get; private set; }

        public List<RefreshToken> RefreshTokens { get; private set; } = [];

        public string? ResetPasswordToken { get; private set; }
        public DateTime? ResetPasswordTokenExpiry { get; private set; }

        private User() { }

        public static User Create(string lastName, string firstName, string? middleName, string email, string passwordHash, string role)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                LastName = lastName,
                FirstName = firstName,
                MiddleName = middleName,
                Email = email,
                PasswordHash = passwordHash,
                Role = role,
                IsEmailConfirmed = false
            };
        }

        public void GenerateConfirmationToken(string token, DateTime expiry)
        {
            ConfirmationToken = token;
            ConfirmationTokenExpiry = expiry;
        }

        public void ConfirmEmail()
        {
            IsEmailConfirmed = true;
            ConfirmationToken = null;
            ConfirmationTokenExpiry = null;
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
