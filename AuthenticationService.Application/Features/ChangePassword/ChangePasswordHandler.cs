using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Exceptions;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.ChangePassword
{
    public record ChangePasswordCommand(string Email, string OldPassword, string NewPassword) : IRequest<bool>;

    internal sealed class ChangePasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork) : IRequestHandler<ChangePasswordCommand, bool>
    {
        public async Task<bool> Handle(ChangePasswordCommand request, CancellationToken ct)
        {
            var user = await userRepository.GetByEmailAsync(request.Email, ct);

            if (user is null || !passwordHasher.Verify(request.OldPassword, user.PasswordHash))
            {
                throw new InvalidCredentialsException("Неверный email или старый пароль.");
            }

            var newHash = passwordHasher.Hash(request.NewPassword);
            user.UpdatePassword(newHash);

            await unitOfWork.SaveChangesAsync(ct);

            return true;
        }
    }
}
