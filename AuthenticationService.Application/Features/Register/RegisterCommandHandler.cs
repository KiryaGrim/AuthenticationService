using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Entities;
using AuthenticationService.Domain.Interfaces;
using MediatR;

namespace AuthenticationService.Application.Features.Register
{
    public record RegisterCommand(string LastName, string FirstName, string? MiddleName, string Email, string Password) : IRequest<bool>;

    internal sealed class RegisterCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork, IEmailService emailService) : IRequestHandler<RegisterCommand, bool>
    {
        public async Task<bool> Handle(RegisterCommand request, CancellationToken ct)
        {
            try
            {
                var existing = await userRepository.GetByEmailAsync(request.Email, ct);
                if (existing is not null) throw new Exception("Пользователь с таким email уже существует");

                var passwordHash = passwordHasher.Hash(request.Password);
                var user = User.Create(request.LastName, request.FirstName, request.MiddleName, request.Email, passwordHash, "Intern");

                var token = Guid.NewGuid().ToString();
                user.GenerateConfirmationToken(token, DateTime.UtcNow.AddHours(24));

                await userRepository.AddAsync(user, ct);
                await unitOfWork.SaveChangesAsync(ct);

                var confirmationLink = $"https://gnosix.ru/auth/confirm-email?token={token}&email={user.Email}";
                await emailService.SendConfirmEmailAsync(user.Email, confirmationLink);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}