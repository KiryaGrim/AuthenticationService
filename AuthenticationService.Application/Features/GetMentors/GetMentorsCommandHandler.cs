using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.GetMentors
{
    public record MentorDto(Guid Id, string LastName, string FirstName, string MiddleName, string Email);

    public record GetMentorsCommand() : IRequest<List<MentorDto>>;

    internal sealed class GetMentorsHandler(IUserRepository userRepository)
    : IRequestHandler<GetMentorsCommand, List<MentorDto>>
    {
        public async Task<List<MentorDto>> Handle(GetMentorsCommand request, CancellationToken ct)
        {
            var mentors = await userRepository.GetUsersByRoleAsync("Mentor", ct);

            return mentors.Select(m => new MentorDto(
                m.Id,
                m.LastName,
                m.FirstName,
                m.MiddleName,
                m.Email
            )).ToList();
        }
    }
}
