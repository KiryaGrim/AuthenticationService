using AuthenticationService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken ct);
        Task AddAsync(User user, CancellationToken ct);
        Task<bool> DeleteAsync(User user, CancellationToken ct);
        Task<User?> GetByIdAsync(Guid userId, CancellationToken ct);
        Task UpdateAsync(User user, CancellationToken ct);
        Task<List<User>> GetUsersByIdsAsync(List<Guid> ids, CancellationToken ct);
        Task<List<User>> GetUsersByRoleAsync(string role, CancellationToken ct);
    }
}
