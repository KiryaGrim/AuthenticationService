using AuthenticationService.Application.Features.ConfirmEmail;
using AuthenticationService.Application.Features.Login;
using AuthenticationService.Application.Features.RecoverPassword;
using AuthenticationService.Application.Features.Register;
using AuthenticationService.Application.Features.ResetPassword;
using AuthenticationService.Presentation.Protos;
using Grpc.Core;
using MediatR;
using LoginResponse = AuthenticationService.Presentation.Protos.LoginResponse;

namespace AuthenticationService.Presentation.Services
{
    public class AuthGrpcService(IMediator mediator) : Auth.AuthBase
    {
        public override async Task<RegisterResponse> Register(
            RegisterRequest request, ServerCallContext context)
        {
            var command = new RegisterCommand(request.Email, request.Password);
            var result = await mediator.Send(command);

            return new RegisterResponse { Success = result };
        }

        public override async Task<ConfirmEmailResponse> ConfirmEmail(
            ConfirmEmailRequest request, ServerCallContext context)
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
    }
}