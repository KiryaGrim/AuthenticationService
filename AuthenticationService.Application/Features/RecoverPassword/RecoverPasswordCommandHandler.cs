using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.RecoverPassword
{
    public record RecoverPasswordCommand(string Email) : IRequest<bool>;

    internal sealed class RecoverPasswordCommandHandler(
        IUserRepository userRepository,
        IEmailService emailService,
        IUnitOfWork unitOfWork) : IRequestHandler<RecoverPasswordCommand, bool>
    {
        public async Task<bool> Handle(RecoverPasswordCommand request, CancellationToken ct)
        {
            var user = await userRepository.GetByEmailAsync(request.Email, ct);

            if (user is null) return true;

            var token = Guid.NewGuid().ToString();
            user.GenerateResetToken(token, DateTime.UtcNow.AddHours(1));

            await unitOfWork.SaveChangesAsync(ct);

            var resetLink = $"https://gnosix.ru/auth/reset-password?token={token}&email={user.Email}";
            await emailService.SendResetPasswordEmailAsync(user.Email, resetLink);

            return true;
        }
    }
}
