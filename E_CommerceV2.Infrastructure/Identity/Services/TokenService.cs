using E_CommerceV2.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_CommerceV2.Infrastructure.Identity.Services
{
    internal class TokenService : ITokenService
    {
        private readonly JwtSetting _jwtSetting;
        public TokenService(IOptions<JwtSetting> options)
        {
            _jwtSetting = options.Value;
        }
        public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
        {
            //get Claims
            var Claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,userId),
                new Claim(ClaimTypes.Email,email),
                new Claim(ClaimTypes.Name,userName)
            };
            Claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            // SignCredentials  [SecretKey,Algorithm]
            //Get SecretKey
            var secretKey = _jwtSetting.SecretKey;
            if (string.IsNullOrEmpty(secretKey))
                throw new InvalidOperationException("JWT SecertKey Is Missing!");
            if (secretKey.Length < 32)
                throw new InvalidOperationException("JWT SecertKey Too Short !");

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var signCredentials = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

            //Create Token
            var token = new JwtSecurityToken
                (
                issuer: _jwtSetting.Issuer,
                audience: _jwtSetting.Audience,
                claims: Claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSetting.ExpirationInMinute),
                signingCredentials: signCredentials

                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
    public class JwtSetting
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationInMinute { get; set; }

    }
}
