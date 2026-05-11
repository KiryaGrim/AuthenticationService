using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Entities;
using AuthenticationService.Domain.Exceptions;
using AuthenticationService.Domain.Interfaces;
using Grpc.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.Login
{
    public record LoginResponse(string AccessToken, string RefreshToken);
    public record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;

    internal sealed class LoginCommandHandler(IUserRepository userRepository,
                                              IRefreshTokenRepository refreshTokenRepository,
                                              IPasswordHasher passwordHasher,
                                              IJwtProvider jwtProvider,
                                              IUnitOfWork unitOfWork) : IRequestHandler<LoginCommand, LoginResponse>
    {
        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken ct)
        {
            var user = await userRepository.GetByEmailAsync(request.Email, ct);

            if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                throw new RpcException(new Status(StatusCode.Unauthenticated, "Неверный email или пароль"));
            }

            if (!user.IsEmailConfirmed)
            {
                throw new RpcException(new Status(StatusCode.Unauthenticated, "Пожалуйста, подтвердите ваш Email перед входом"));
            }

            var accessToken = jwtProvider.GenerateAccessToken(user);
            var refreshTokenValue = jwtProvider.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = refreshTokenValue,
                ExpiryDate = DateTime.UtcNow.AddDays(30),
                UserId = user.Id
            };

            await refreshTokenRepository.AddAsync(refreshToken, ct);

            await unitOfWork.SaveChangesAsync(ct);

            return new LoginResponse(accessToken, refreshTokenValue);
        }
    }
}
