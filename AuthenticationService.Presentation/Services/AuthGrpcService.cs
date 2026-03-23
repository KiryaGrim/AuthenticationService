using AuthenticationService.Application.Features.ChangePassword;
using AuthenticationService.Application.Features.Login;
using AuthenticationService.Application.Features.Register;
using AuthenticationService.Presentation.Protos;
using Grpc.Core;
using MediatR;
using LoginResponse = AuthenticationService.Presentation.Protos.LoginResponse;
using ChangePasswordResponse = AuthenticationService.Presentation.Protos.ChangePasswordResponse;

namespace AuthenticationService.Presentation.Services
{
    public class AuthGrpcService(IMediator mediator) : Auth.AuthBase
    {
        public override async Task<RegisterResponse> Register(
            RegisterRequest request, ServerCallContext context)
        {
            var command = new RegisterCommand(request.Email, request.Password);
            var result = await mediator.Send(command);

            return new RegisterResponse { UserId = result.ToString() };
        }

        public override async Task<LoginResponse> Login(
            LoginRequest request, ServerCallContext context)
        {
            var command = new LoginCommand(request.Email, request.Password);
            var result = await mediator.Send(command);

            return new LoginResponse { AccessToken = result.AccessToken.ToString(), RefreshToken = result.RefreshToken.ToString() };
        }

        public override async Task<ChangePasswordResponse> ChangePassword(ChangePasswordRequest request, ServerCallContext context)
        {
            var command = new ChangePasswordCommand(request.Email, request.OldPassword, request.NewPassword);

            var result = await mediator.Send(command);

            return new ChangePasswordResponse { Success = result };
        }
    }
}
