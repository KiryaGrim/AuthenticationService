using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Domain.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; init; }
        public string Token { get; init; } = string.Empty;
        public DateTime ExpiryDate { get; init; }
        public Guid UserId { get; init; }
        public bool IsRevoked { get; private set; }

        public bool IsExpired => DateTime.UtcNow >= ExpiryDate;
        public bool IsActive => !IsRevoked && !IsExpired;

        public void Revoke() => IsRevoked = true;

        public User User { get; set; } = null!;
    }
}
