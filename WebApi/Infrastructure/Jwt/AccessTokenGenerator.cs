using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebApi.Defaults.Jwt;

namespace WebApi.Infrastructure.Jwt
{
    public class AccessTokenGenerator
    {
        private readonly UserManager<GUVUser> _userManager;

        public AccessTokenGenerator(
            UserManager<GUVUser> userManager_)
        {
            _userManager = userManager_;
        }

        public async Task<JwtSecurityToken> GenerateTokenAsync(GUVUser user_, IEnumerable<GUVRole> roles_, IEnumerable<Claim> claims_, CancellationToken token_)
        {

            if (token_.IsCancellationRequested)
                token_.ThrowIfCancellationRequested();

            var claimsTotal = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user_.UserName!),
                 new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
                new Claim(type: ClaimTypes.NameIdentifier, value: user_.Id.ToString())
            };
            claimsTotal.AddRange(claims_);

            // Добавляем роли в токен
            claimsTotal.AddRange(roles_.Select(r => new Claim(ClaimTypes.Role, r.Name!)));

            var key = AccessTokenOptions.GetSymmetricSecurityKey();
            var creds = new SigningCredentials(key, AccessTokenOptions.SecurityAlgorithm);

            //AuthOptions

            var token = new JwtSecurityToken(
                issuer: AccessTokenOptions.Issurer,
                audience: AccessTokenOptions.Audience,
                claims: claimsTotal,
                expires: DateTime.UtcNow.AddTicks(AccessTokenOptions.Ticks),
                signingCredentials: creds
                );

            return await Task.FromResult(token);

        }
        public JwtSecurityToken GenerateToken(GUVUser user_, IEnumerable<GUVRole> roles_, IEnumerable<Claim> claims_)
        {
            var claimsTotal = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user_.UserName!),
                 new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
                new Claim(type: ClaimTypes.NameIdentifier, value: user_.Id.ToString())
            };
            claimsTotal.AddRange(claims_);

            // Добавляем роли в токен
            claimsTotal.AddRange(roles_.Select(r => new Claim(ClaimTypes.Role, r.Name!)));

            var key = AccessTokenOptions.GetSymmetricSecurityKey();
            var creds = new SigningCredentials(key, AccessTokenOptions.SecurityAlgorithm);

            //AuthOptions

            var token = new JwtSecurityToken(
                issuer: AccessTokenOptions.Issurer,
                audience: AccessTokenOptions.Audience,
                claims: claimsTotal,
                expires: DateTime.UtcNow.AddTicks(AccessTokenOptions.Ticks),
                signingCredentials: creds
                );

            return token;

        }
    }
}
