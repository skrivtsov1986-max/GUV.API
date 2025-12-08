using Domain.Infrastructure;
using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WebApi.Defaults.Jwt;

namespace WebApi.Infrastructure.Jwt
{
    public class JwtService : IJwtService
    {
        private readonly SignInManager<GUVUser> _signInManager = null;
        private readonly RoleManager<GUVRole> _roleManager = null;

        public JwtService(
            SignInManager<GUVUser> signInManager_,
            RoleManager<GUVRole> roleManager_
            )
        {
            _signInManager = signInManager_;
            _roleManager = roleManager_;
        }
        
        public async Task<JwtSecurityToken> GetJwtAsync(ILoginRequest loginData_, CancellationToken token_)
        {
            var user = await _signInManager.UserManager.FindByNameAsync(loginData_.UserName);
            if (user == null)
                throw new UnauthorizedAccessException($"Пользователь '{loginData_.UserName}' не найден");

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginData_.Password, false);
            if (!result.Succeeded)
                throw new UnauthorizedAccessException("Неверный пароль");
            
            // Если дошли сюда – пароль верный
            var rolesStr = await _signInManager.UserManager.GetRolesAsync(user);

            var roles = _roleManager.Roles.Where(rl => rolesStr.Contains(rl.Name!)).ToList();

            List<Claim> claims = new List<Claim>();
            foreach (var role in roles)
                claims.AddRange(await _roleManager.GetClaimsAsync(role));


            var jwt = generateJwtToken(user, roles, claims);
            return jwt;
            

            
        }
        public JwtSecurityToken GetJwt(ILoginRequest credentials_)
        {
            throw new NotImplementedException();
        }

        private JwtSecurityToken generateJwtToken(GUVUser user_, IEnumerable<GUVRole> roles_, IEnumerable<Claim> claims_)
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
