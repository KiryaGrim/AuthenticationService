using AuthenticationService.Application.Features.Login;
using AuthenticationService.Application.Interfaces;
using AuthenticationService.Domain.Entities;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.Refresh
{
    public record RefreshTokenCommand(string RefreshToken) : IRequest<LoginResponse>;

    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, LoginResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtProvider _jwtProvider;

        public RefreshTokenHandler(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IUnitOfWork unitOfWork,
            IJwtProvider jwtProvider)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
            _jwtProvider = jwtProvider;
        }

        public async Task<LoginResponse> Handle(RefreshTokenCommand request, CancellationToken ct)
        {
            var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, ct);

            if (existingToken == null)
                throw new Exception("Invalid refresh token");

            if (existingToken.ExpiryDate < DateTime.UtcNow)
            {
                await _refreshTokenRepository.DeleteAsync(existingToken, ct);
                await _unitOfWork.SaveChangesAsync(ct);
                throw new Exception("Refresh token expired");
            }

            var user = await _userRepository.GetByIdAsync(existingToken.UserId, ct);
            if (user == null)
                throw new Exception("User not found");

            await _refreshTokenRepository.DeleteAsync(existingToken, ct);

            var newAccessToken = _jwtProvider.GenerateAccessToken(user);
            var newRefreshTokenString = _jwtProvider.GenerateRefreshToken();

            var newRefreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = newRefreshTokenString,
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddDays(30)
            };

            await _refreshTokenRepository.AddAsync(newRefreshToken, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return new LoginResponse(newAccessToken, newRefreshTokenString);
        }
    }
}
