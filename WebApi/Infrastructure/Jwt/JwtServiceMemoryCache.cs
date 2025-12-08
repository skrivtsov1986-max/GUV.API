using Domain.Infrastructure;
using Microsoft.Extensions.Caching.Memory;
using NuGet.Protocol;
using System.IdentityModel.Tokens.Jwt;

namespace WebApi.Infrastructure.Jwt
{
    
    public class JwtServiceMemoryCache : JwtServiceDecorator
    {

        private string _jwtCacheKeyFormat = "jwt:{0}";
        private readonly IMemoryCache _memoryCache;
        public JwtServiceMemoryCache(IMemoryCache memoryCache_, IJwtService jwtService_) : base(jwtService_) { 
        
            _memoryCache = memoryCache_;
        }

        public override JwtSecurityToken GetJwt(ILoginRequest credentials_)
        {
            throw new NotImplementedException();
        }


        public override async Task<JwtSecurityToken> GetJwtAsync(ILoginRequest credentials_, CancellationToken cToken_)
        {
            JwtSecurityToken jwt = null;
            string cacheKey = string.Format(_jwtCacheKeyFormat, credentials_.UserName);

            
            if (_memoryCache.TryGetValue(cacheKey, out jwt))
                return jwt;
            else
            {
                jwt = await base.GetJwtAsync(credentials_, cToken_);
                _memoryCache.Set(cacheKey, jwt,
                    new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = jwt.ValidTo
                    }
                    );
                return jwt;
            }
        }


       

    }





    public abstract class JwtServiceDecorator : IJwtService
    {

        private readonly IJwtService _jwtService;
        public JwtServiceDecorator(IJwtService jwtService_)
        {
            _jwtService = jwtService_;
        }

        public virtual JwtSecurityToken GetJwt(ILoginRequest credentials_)
        {
            return _jwtService.GetJwt(credentials_);
        }

        public virtual async Task<JwtSecurityToken> GetJwtAsync(ILoginRequest credentials_, CancellationToken token_)
        {
            return await _jwtService.GetJwtAsync(credentials_, token_);
        }
    }
}



