using AuthenticationService.Domain.Entities;
using AuthenticationService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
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

        public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct)
        {
            return await context.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token == token, ct);
        }

        public async Task<RefreshToken?> GetTokenWithUserAsync(string token, CancellationToken ct)
        {
            return await context.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == token, ct);
        }

        public Task DeleteAsync(RefreshToken token, CancellationToken ct)
        {
            context.RefreshTokens.Remove(token);
            return Task.CompletedTask;
        }
    }
}
