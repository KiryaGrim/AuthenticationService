using AuthenticationService.Domain.DTOs;
using AuthenticationService.Domain.Entities;
using AuthenticationService.Domain.Interfaces;
using MediatR;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Features.GetProfile
{
    public record GetProfileQuery(Guid UserId) : IRequest<UserProfileDto>;

    public class GetProfileHandler : IRequestHandler<GetProfileQuery, UserProfileDto>
    {
        private readonly IUserRepository _repository;
        public GetProfileHandler(IUserRepository repository) => _repository = repository;

        public async Task<UserProfileDto> Handle(GetProfileQuery request, CancellationToken ct)
        {
            var user = await _repository.GetByIdAsync(request.UserId, ct)
                       ?? throw new NotFoundException("User not found");
            return new UserProfileDto(user.LastName, user.FirstName, user.MiddleName, user.Email);
        }
    }
}
