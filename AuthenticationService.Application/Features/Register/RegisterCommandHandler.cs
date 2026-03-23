using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Entities;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.Register
{
    public record RegisterCommand(string Email, string Password) : IRequest<Guid>;

    internal sealed class RegisterCommandHandler(IUserRepository userRepository,
                                                 IPasswordHasher passwordHasher,
                                                 IUnitOfWork unitOfWork) : IRequestHandler<RegisterCommand, Guid>
    {
        public async Task<Guid> Handle(RegisterCommand request, CancellationToken ct)
        {
            var existing = await userRepository.GetByEmailAsync(request.Email, ct);
            if (existing is not null) throw new Exception("Пользователь с таким email уже существует");

            var passwordHash = passwordHasher.Hash(request.Password);
            var user = User.Create(request.Email, passwordHash);

            await userRepository.AddAsync(user, ct);
            await unitOfWork.SaveChangesAsync(ct);

            return user.Id;
        }
    }
}
