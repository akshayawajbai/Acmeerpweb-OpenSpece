using Acme.Application.DTOs;
using Acme.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Features.Auth
{
    public class AuthService
    {
        private readonly IUserRepository _repo;
        private readonly ITokenService _tokenService;

        private readonly IEncryptionService _encryption;

        public AuthService(
            IUserRepository repo,
            ITokenService tokenService,
            IEncryptionService encryption)
        {
            _repo = repo;
            _tokenService = tokenService;
            _encryption = encryption;
        }

        public async Task<string?> Login(LoginRequestDto request)
        {
            var user = await _repo.GetByUserNameAsync(request.UserName);

            if (user == null)
                return null;

            var encryptedInput = _encryption.Encrypt(request.Password);

            if (encryptedInput != user.Password)
                return null;

            return _tokenService.GenerateToken(user);
        }
    }
}
