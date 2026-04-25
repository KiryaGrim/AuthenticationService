using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Exceptions;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.ResetPassword
{
    public record ResetPasswordCommand(string Email, string Token, string NewPassword) : IRequest<bool>;

    internal sealed class ResetPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork) : IRequestHandler<ResetPasswordCommand, bool>
    {
        public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken ct)
        {
            var user = await userRepository.GetByEmailAsync(request.Email, ct);

            if (user is null ||
                user.ResetPasswordToken != request.Token ||
                user.ResetPasswordTokenExpiry < DateTime.UtcNow)
            {
                return false;
            }

            var newHash = passwordHasher.Hash(request.NewPassword);
            user.UpdatePassword(newHash);

            await unitOfWork.SaveChangesAsync(ct);
            return true;
        }
    }
}
