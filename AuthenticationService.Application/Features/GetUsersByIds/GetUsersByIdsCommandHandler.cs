using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.GetUsersByIds
{
    public record UserDetailsDto(Guid Id, string LastName, string FirstName, string MiddleName);

    public record GetUsersByIdsCommand(List<Guid> UserIds) : IRequest<List<UserDetailsDto>>;

    internal sealed class GetUsersByIdsCommandHandler(IUserRepository userRepository)
        : IRequestHandler<GetUsersByIdsCommand, List<UserDetailsDto>>
    {
        public async Task<List<UserDetailsDto>> Handle(GetUsersByIdsCommand request, CancellationToken ct)
        {
            if (request.UserIds == null || !request.UserIds.Any())
            {
                return new List<UserDetailsDto>();
            }

            var users = await userRepository.GetUsersByIdsAsync(request.UserIds, ct);

            return users.Select(u => new UserDetailsDto(
                u.Id,
                u.LastName,
                u.FirstName,
                u.MiddleName
            )).ToList();
        }
    }
}
