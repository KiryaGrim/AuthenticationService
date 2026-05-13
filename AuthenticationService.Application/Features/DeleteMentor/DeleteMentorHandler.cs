using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.DeleteMentor
{
    public record DeleteMentorCommand(Guid Id) : IRequest<bool>;

    internal sealed class DeleteMentorHandler(IUserRepository userRepository)
    : IRequestHandler<DeleteMentorCommand, bool>
    {
        public async Task<bool> Handle(DeleteMentorCommand request, CancellationToken ct)
        {
            var user = await userRepository.GetByIdAsync(request.Id, ct);

            if (user == null || user.Role != "Mentor")
                return false;

            return await userRepository.DeleteAsync(user, ct);
        }
    }
}
