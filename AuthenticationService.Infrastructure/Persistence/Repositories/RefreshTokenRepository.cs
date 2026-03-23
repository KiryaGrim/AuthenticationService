using AuthenticationService.Domain.Entities;
using AuthenticationService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Infrastructure.Persistence.Repositories
{
    public class RefreshTokenRepository(AuthDbContext context) : IRefreshTokenRepository
    {
        public async Task AddAsync(RefreshToken token, CancellationToken ct)
        {
            await context.RefreshTokens.AddAsync(token, ct);
        }
    }
}
