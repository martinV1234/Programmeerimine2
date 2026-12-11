using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Authentication.Jwt;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;

namespace KooliProjekt.Application.Features.Authentication
{
    public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<string>>
    {
        private const string InvalidCredentialsError = "Invalid e-mail or password.";

        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtTokenBuilder _tokenBuilder;

        public AuthenticateCommandHandler(IUnitOfWork unitOfWork, JwtTokenBuilder tokenBuilder)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _tokenBuilder = tokenBuilder ?? throw new ArgumentNullException(nameof(tokenBuilder));
        }

        public async Task<OperationResult<string>> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var response = new OperationResult<string>();
            if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrEmpty(request.Password))
            { response.AddError(InvalidCredentialsError); return response; }
            var user = await _unitOfWork
                .Users
                .FirstOrDefaultAsync(u => u.Email == request.UserName, cancellationToken);

            if (user == null || !PasswordHelper.Verify(request.Password, user.Password))
            {
                response.AddError(InvalidCredentialsError);

                return response;
            }

            if (!user.Password.StartsWith("PBKDF2$"))
            {
                user.Password = PasswordHelper.Hash(request.Password);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email)
            };
            if (user.IsAdmin) claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            var token = _tokenBuilder.GenerateToken(claims.ToArray());

            response.Value = token;

            return response;
        }
    }
}
