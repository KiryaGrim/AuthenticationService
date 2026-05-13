using AuthenticationService.Domain.Interfaces;
using Grpc.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.GetMentor
{
    public record GetMentorCommand(Guid Id) : IRequest<GetMentorResponseDto>;

    public record GetMentorResponseDto(
        Guid Id, string LastName, string FirstName, string? MiddleName, string Email);

    internal sealed class GetMentorCommandHandler(IUserRepository userRepository)
    : IRequestHandler<GetMentorCommand, GetMentorResponseDto>
    {
        public async Task<GetMentorResponseDto> Handle(GetMentorCommand request, CancellationToken ct)
        {
            var user = await userRepository.GetByIdAsync(request.Id, ct);

            if (user.Role != "Mentor")
                throw new RpcException(new Status(StatusCode.PermissionDenied, "Пользователь не является ментором"));

            return new GetMentorResponseDto(
                user.Id,
                user.LastName,
                user.FirstName,
                user.MiddleName,
                user.Email);
        }
    }
}
