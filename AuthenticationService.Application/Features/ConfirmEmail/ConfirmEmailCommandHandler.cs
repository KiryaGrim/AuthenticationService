using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.ConfirmEmail
{
    public record ConfirmEmailCommand(string Email, string Token) : IRequest<bool>;

    internal sealed class ConfirmEmailCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<ConfirmEmailCommand, bool>
    {
        public async Task<bool> Handle(ConfirmEmailCommand request, CancellationToken ct)
        {
            var user = await userRepository.GetByEmailAsync(request.Email, ct);

            if (user is null ||
                user.ConfirmationToken != request.Token ||
                user.ConfirmationTokenExpiry < DateTime.UtcNow)
            {
                return false;
            }

            user.ConfirmEmail();
            await unitOfWork.SaveChangesAsync(ct);

            return true;
        }
    }
}
