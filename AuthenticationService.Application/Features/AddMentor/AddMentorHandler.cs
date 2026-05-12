using AuthenticationService.Application.Features.Register;
using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Entities;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.AddMentor
{
    public record AddMentorCommand(string LastName, string FirstName, string? MiddleName, string Email, string Password) : IRequest<bool>;

    internal sealed class AddMentorCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork, IEmailService emailService) : IRequestHandler<AddMentorCommand, bool>
    {
        public async Task<bool> Handle(AddMentorCommand request, CancellationToken ct)
        {
            try
            {
                var existing = await userRepository.GetByEmailAsync(request.Email, ct);
                if (existing is not null) throw new Exception("Пользователь с таким email уже существует");

                var passwordHash = passwordHasher.Hash(request.Password);
                var user = User.Create(request.LastName, request.FirstName, request.MiddleName, request.Email, passwordHash, "Mentor");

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
