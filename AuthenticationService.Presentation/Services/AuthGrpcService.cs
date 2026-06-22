using AuthenticationService.Application.Features.AddMentor;
using AuthenticationService.Application.Features.ChangeProfile;
using AuthenticationService.Application.Features.ConfirmEmail;
using AuthenticationService.Application.Features.DeleteMentor;
using AuthenticationService.Application.Features.EditMentor;
using AuthenticationService.Application.Features.GetMentor;
using AuthenticationService.Application.Features.GetMentors;
using AuthenticationService.Application.Features.GetProfile;
using AuthenticationService.Application.Features.GetUsersByIds;
using AuthenticationService.Application.Features.Login;
using AuthenticationService.Application.Features.RecoverPassword;
using AuthenticationService.Application.Features.Refresh;
using AuthenticationService.Application.Features.Register;
using AuthenticationService.Application.Features.ResetPassword;
using AuthenticationService.Presentation.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LoginResponse = AuthenticationService.Presentation.Protos.LoginResponse;

namespace AuthenticationService.Presentation.Services
{
    public class AuthGrpcService(IMediator mediator) : Auth.AuthBase
    {
        public override async Task<RegisterResponse> Register(RegisterRequest request, ServerCallContext context)
        {
            var command = new RegisterCommand(request.LastName, request.FirstName, request.MiddleName, request.Email, request.Password);
            var result = await mediator.Send(command);

            return new RegisterResponse { Success = result };
        }

        [Authorize(Roles = "Admin")]
        public override async Task<AddMentorResponse> AddMentor(AddMentorRequest request, ServerCallContext context)
        {
            var command = new AddMentorCommand(request.LastName, request.FirstName, request.MiddleName, request.Email, request.Password);
            var result = await mediator.Send(command);

            return new AddMentorResponse { Success = result };
        }

        [Authorize(Roles = "Admin")]
        public override async Task<EditMentorResponse> EditMentor(EditMentorRequest request, ServerCallContext context)
        {
            if (!Guid.TryParse(request.Id, out var mentorId))
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат GUID ментора"));
            }

            var result = await mediator.Send(new EditMentorCommand(
                mentorId,
                request.NewLastName,
                request.NewFirstName,
                request.NewMiddleName,
                request.NewPassword));

            return new EditMentorResponse { Success = result };
        }

        public override async Task<ConfirmEmailResponse> ConfirmEmail(ConfirmEmailRequest request, ServerCallContext context)
        {
            var command = new ConfirmEmailCommand(request.Email, request.Token);
            var result = await mediator.Send(command);

            return new ConfirmEmailResponse { Success = result };
        }

        public override async Task<LoginResponse> Login(
            LoginRequest request, ServerCallContext context)
        {
            var command = new LoginCommand(request.Email, request.Password);
            var result = await mediator.Send(command);

            return new LoginResponse
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken
            };
        }

        public override async Task<ResetPasswordResponse> ResetPassword(ResetPasswordRequest request, ServerCallContext context)
        {
            var result = await mediator.Send(new ResetPasswordCommand(
                request.Email,
                request.Token,
                request.NewPassword));

            return new ResetPasswordResponse { Success = result };
        }

        public override async Task<RecoverPasswordResponse> RecoverPassword(
            RecoverPasswordRequest request, ServerCallContext context)
        {
            var command = new RecoverPasswordCommand(request.Email);
            var result = await mediator.Send(command);

            return new RecoverPasswordResponse { Success = result };
        }

        [Authorize]
        public override async Task<GetProfileResponse> GetProfile(Empty request, ServerCallContext context)
        {
            var userId = GetUserIdFromContext(context);
            var result = await mediator.Send(new GetProfileQuery(userId));

            return new GetProfileResponse
            {
                LastName = result.LastName,
                FirstName = result.FirstName,
                MiddleName = result.MiddleName ?? "",
                Email = result.Email
            };
        }

        [Authorize]
        public override async Task<ChangeProfileResponse> ChangeProfile(ChangeProfileRequest request, ServerCallContext context)
        {
            var userId = GetUserIdFromContext(context);

            var result = await mediator.Send(new ChangeProfileCommand(
                userId,
                request.NewLastName,
                request.NewFirstName,
                request.NewMiddleName,
                request.NewPassword));

            return new ChangeProfileResponse { Success = result };
        }

        private Guid GetUserIdFromContext(ServerCallContext context)
        {
            var httpContext = context.GetHttpContext();
            var claim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                throw new RpcException(new Status(StatusCode.Unauthenticated, "User identity not found"));

            return Guid.Parse(claim.Value);
        }

        [Authorize(Roles = "Admin")]
        public override async Task<GetMentorsResponse> GetMentors(GetMentorsRequest request, ServerCallContext context)
        {
            var mentors = await mediator.Send(new GetMentorsCommand(), context.CancellationToken);

            var response = new GetMentorsResponse();

            response.Mentors.AddRange(mentors.Select(m => new MentorItem
            {
                Id = m.Id.ToString(),
                FirstName = m.FirstName,
                LastName = m.LastName,
                MiddleName = m.MiddleName,
                Email = m.Email
            }));

            return response;
        }

        [Authorize(Roles = "Admin")]
        public override async Task<GetMentorResponse> GetMentor(GetMentorRequest request, ServerCallContext context)
        {
            if (!Guid.TryParse(request.Id, out var mentorId))
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат GUID"));
            }

            var result = await mediator.Send(new GetMentorCommand(mentorId), context.CancellationToken);

            if (result == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Ментор не найден"));
            }

            return new GetMentorResponse
            {
                Mentor = new MentorItem
                {
                    Id = result.Id.ToString(),
                    LastName = result.LastName,
                    FirstName = result.FirstName,
                    MiddleName = result.MiddleName ?? string.Empty,
                    Email = result.Email
                }
            };
        }

        [Authorize(Roles = "Admin")]
        public override async Task<Empty> DeleteMentor(DeleteMentorRequest request, ServerCallContext context)
        {
            if (!Guid.TryParse(request.Id, out var mentorId))
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат GUID"));
            }

            var result = await mediator.Send(new DeleteMentorCommand(mentorId), context.CancellationToken);

            if (!result)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Ментор не найден или роль не совпадает"));
            }

            return new Empty();
        }

        public override async Task<LoginResponse> Refresh(RefreshRequest request, ServerCallContext context)
        {
            var command = new RefreshTokenCommand(request.RefreshToken);
            var result = await mediator.Send(command);

            return new LoginResponse
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken
            };
        }

        [Authorize]
        public override async Task<GetUsersByIdsResponse> GetUsersByIds(GetUsersByIdsRequest request, ServerCallContext context)
        {
            var userIds = request.UserIds
                .Select(id => Guid.TryParse(id, out var guid) ? guid : Guid.Empty)
                .Where(guid => guid != Guid.Empty)
                .ToList();

            var query = new GetUsersByIdsCommand(userIds);

            var usersDto = await mediator.Send(query, context.CancellationToken);

            var response = new GetUsersByIdsResponse();

            response.Users.AddRange(usersDto.Select(u => new UserDetailsItem
            {
                Id = u.Id.ToString(),
                LastName = u.LastName,
                FirstName = u.FirstName,
                MiddleName = u.MiddleName
            }));

            return response;
        }
    }
}