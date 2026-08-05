
using ECommerce.Application.Authentication.JwtOptions;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Users
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<string>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IOptionsMonitor<JwtOptions> _jwtOptionsMonitor;

        public LoginCommandHandler(IUserRepository userRepository, IOptionsMonitor<JwtOptions> jwtOptionsMonitor)
        {
            this._userRepository = userRepository;
            this._jwtOptionsMonitor = jwtOptionsMonitor;
        }

        private string GenerateToken(User user)
        {
            var jwtOptions = _jwtOptionsMonitor.CurrentValue;

            var handler = new JwtSecurityTokenHandler();

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtOptions.Issuer,
                Audience = jwtOptions.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(
                   Encoding.UTF8.GetBytes(jwtOptions.SigningKey)), SecurityAlgorithms.HmacSha256),

                Subject = new ClaimsIdentity(new Claim[]
                {
                    new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new(ClaimTypes.Role, user.RoleId.ToString())
                })
            };

            var securityToken = handler.CreateToken(descriptor);

            var token = handler.WriteToken(securityToken);

            return token;
        }

        public async Task<Result<string>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.LoginAsync(request.Email, request.Password);

            if (user == null)
                return Result<string>.Failure(UserErrors.IncorrectCredentials);

            var token = GenerateToken(user);

            return Result<string>.Success(token);
        }
    }
}