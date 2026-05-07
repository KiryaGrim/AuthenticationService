using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Exceptions;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.ChangeProfile
{
    public record ChangeProfileCommand(Guid UserId, string LastName, string FirstName, string? MiddleName, string? NewPassword) : IRequest<bool>;

    public class ChangeProfileHandler : IRequestHandler<ChangeProfileCommand, bool>
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher _hasher;
        private readonly IUnitOfWork _unitOfWork;

        public ChangeProfileHandler(IUserRepository repository, IPasswordHasher hasher, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _hasher = hasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(ChangeProfileCommand request, CancellationToken ct)
        {
            var user = await _repository.GetByIdAsync(request.UserId, ct)
                       ?? throw new NotFoundException("Пользователь не найден");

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
