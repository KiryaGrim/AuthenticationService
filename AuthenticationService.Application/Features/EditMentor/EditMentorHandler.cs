using AuthenticationService.Application.Features.ChangeProfile;
using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Exceptions;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.EditMentor
{
    public record EditMentorCommand(Guid UserId, string LastName, string FirstName, string? MiddleName, string? NewPassword) : IRequest<bool>;

    public class EditMentorHandler : IRequestHandler<EditMentorCommand, bool>
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher _hasher;
        private readonly IUnitOfWork _unitOfWork;

        public EditMentorHandler(IUserRepository repository, IPasswordHasher hasher, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _hasher = hasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(EditMentorCommand request, CancellationToken ct)
        {
            var user = await _repository.GetByIdAsync(request.UserId, ct)
                        ?? throw new NotFoundException("Ментор не найден");

            if (user.Role != "Mentor")
            {
                throw new InvalidOperationException("Данный пользователь не является ментором");
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.MiddleName = request.MiddleName;

            if (!string.IsNullOrWhiteSpace(request.NewPassword))
            {
                var hashedValue = _hasher.Hash(request.NewPassword);
                user.UpdatePassword(hashedValue);
            }

            await _repository.UpdateAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return true;
        }
    }
}
