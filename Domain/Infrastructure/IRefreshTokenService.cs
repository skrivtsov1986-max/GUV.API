using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Infrastructure
{
    public  interface IRefreshTokenService
    {
        /// <summary>
        /// У одного пользователя только один Refresh-Токен.
        /// Поэтому при создание нового refresh-токена, автоматически отзывается текущий refresh-токен(если он есть).
        /// Для отзыва скомпрометированного refresh-токена использовать этот же метод
        /// </summary>
        /// <param name="login_">логин/пароль</param>
        /// <returns>Возвращаем пользователю новый Refresh-токен</returns>
        RefreshToken CreateRefreshToken(ILoginRequest login_);
        /// <summary>
        /// У одного пользователя только один Refresh-Токен.
        /// Поэтому при создание нового refresh-токена, автоматически отзывается текущий refresh-токен(если он есть).
        /// Для отзыва скомпрометированного refresh-токена использовать этот же метод
        /// </summary>
        /// <param name="login_">логин/пароль</param>
        /// <param name="token_"></param>
        /// <returns>Возвращаем пользователю новый Refresh-токен</returns>
        Task<RefreshToken> CreateRefreshTokenAsync(ILoginRequest login_, CancellationToken token_);
    }
}
