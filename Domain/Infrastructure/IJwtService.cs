using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Infrastructure
{
    public interface IJwtService
    {

        JwtSecurityToken GetJwt(ILoginRequest credentials_);
        Task<JwtSecurityToken> GetJwtAsync(ILoginRequest credentials_, CancellationToken token_);

    }
}
