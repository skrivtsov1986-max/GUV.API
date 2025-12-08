using Domain.Infrastructure;
using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using WebApi.Defaults.Jwt;

namespace WebApi.Infrastructure.Jwt
{
    public class RefreshTokenGenerator
    {
        private readonly UserManager<GUVUser> _userManager;

        public RefreshTokenGenerator(
            UserManager<GUVUser> userManager_)
        {
            _userManager = userManager_;
        }

        public async Task<RefreshToken> CreateRefreshTokenAsync(GUVUser user_, CancellationToken token_)
        {

            if (token_.IsCancellationRequested)
                token_.ThrowIfCancellationRequested();

            var rfshTokenNew = new RefreshToken()
            {
                 UserId = user_.Id,
                Token = await generateRefreshTokenAsync(user_, token_),
                ValidToOnUTC = DateTime.UtcNow.AddTicks(RefreshTokenOptions.RefreshTokenTicks),
                CreatedOnUTC = DateTime.UtcNow
            };

            return rfshTokenNew;


        }


        protected async virtual Task<string> generateRefreshTokenAsync(GUVUser user_, CancellationToken cToken_)
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            return await Task.FromResult(token);

        }
    }
}
