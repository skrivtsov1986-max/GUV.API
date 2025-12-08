using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Infrastructure
{
    public interface IJwtAccessRefreshService
    {
        /// <summary>
        /// Получить пару access, refresh-токены.
        /// Если есть старые то они удаляются. Новые создаются, сохраняются в memoryCache и возвращаются пользователю
        /// Метод подходит для отзыва старого, скомпрометированного Refresh-токена
        /// </summary>
        /// <param name="credentials_"></param>
        /// <returns>Пара access, refresh-токены</returns>
        IAccessRefreshTokensResponse Login(ILoginRequest credentials_);

        /// <summary>
        /// Получить пару access, refresh-токены.
        /// Если есть старые то они удаляются. Новые создаются, сохраняются в memoryCache и возвращаются пользователю
        /// </summary>
        /// <param name="credentials_"></param>
        /// <returns>Пара access, refresh-токены</returns>
        Task<IAccessRefreshTokensResponse> LoginAsync(ILoginRequest credentials_, CancellationToken token_);


        /// <summary>
        /// Получить access токен по refresh-токену
        /// </summary>
        /// <param name="refreshToken_"></param>
        /// <returns></returns>
        Task<IAccessTokenResponse> GetAccessTokenAsync(string refreshToken_, CancellationToken cToken_);

    }




    public interface IAccessRefreshTokensResponse
    {

        public JwtSecurityToken AccessToken { get; set; }

        public RefreshToken RefreshToken { get; set; }

    }

    public interface IAccessTokenResponse
    {
        public string UserName { get; set; }
        public JwtSecurityToken AccessToken { get; set; }


    }
}
