using Azure;
using Azure.Core;
using Domain.Infrastructure;
using WebApi.Infrastructure;
using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using NuGet.Packaging.Signing;
using NuGet.Protocol;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebApi.Defaults.Jwt;

namespace WebApi.Infrastructure.Jwt
{
    public class JwtAccessRefreshService : IJwtAccessRefreshService
    {
        private readonly IMemoryCache _memoryCache = null;

        private readonly UserManager<GUVUser> _userManager = null;
        private readonly SignInManager<GUVUser> _signInManager = null;
        private readonly RoleManager<GUVRole> _roleManager = null;

        private readonly AccessTokenGenerator _accessTokenGen = null;
        private readonly RefreshTokenGenerator _refreshTokenGen = null;

        private readonly ApplicationDbContext _appDbContext = null;


        private string _jwtAccessCacheKeyFormat = "jwt_access:{0}";
        private string _jwtRefreshCacheKeyFormat = "jwt_refresh:{0}";

        public JwtAccessRefreshService(
            IMemoryCache memoryCache_,
            AccessTokenGenerator accessTokenGen_,
            RefreshTokenGenerator refreshTokenGen_,

            UserManager<GUVUser> userManager_,
            SignInManager<GUVUser> signInManager_,
            RoleManager<GUVRole> roleManager_,
            ApplicationDbContext appDbContext_

            )
        {
            _userManager = userManager_;
            _signInManager = signInManager_;
            _roleManager = roleManager_;
            _memoryCache = memoryCache_;

            _accessTokenGen = accessTokenGen_;
            _refreshTokenGen = refreshTokenGen_;
            _appDbContext = appDbContext_;

        }



        /// <summary>
        /// Получить пару access, refresh-токены.
        /// Если есть старые то они удаляются. Новые создаются, сохраняются в memoryCache и возвращаются пользователю
        /// Метод подходит для отзыва старого, скомпрометированного Refresh-токена
        /// </summary>
        /// <param name="login_"></param>
        /// <returns>Пара access, refresh-токены</returns>
        public IAccessRefreshTokensResponse Login(ILoginRequest login_)
        {
            throw new NotImplementedException();

        }

        /// <summary>
        /// Получить пару access, refresh-токены.
        /// Если есть старые то они удаляются. Новые создаются, сохраняются в memoryCache и возвращаются пользователю
        /// </summary>
        /// <param name="loginData_"></param>
        /// <returns>Пара access, refresh-токены</returns>
        public async Task<IAccessRefreshTokensResponse> LoginAsync(ILoginRequest loginData_, CancellationToken token_)
        {
            var user = await _userManager.FindByNameAsync(loginData_.UserName);
            if (user == null)
                throw new UnauthorizedAccessException($"Пользователь '{loginData_.UserName}' не найден");

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginData_.Password, false);
            if (!result.Succeeded)
                throw new UnauthorizedAccessException("Неверный пароль");

            var roles = await getRolesAsync(user).ToListAsync();
            var claims = await getClaimsAsync(user).ToListAsync();


            var accessToken = await _accessTokenGen.GenerateTokenAsync(user, roles, claims, token_);
            var refreshToken = await _refreshTokenGen.CreateRefreshTokenAsync(user, token_);

            setAccessTokenToCache(user, accessToken);
            setRefreshTokenToCache(refreshToken);
            createOrUpdateRefreshTokenIntoDbForUser(user, refreshToken, token_);

            return new AccessRefreshResponseIn
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }



        /// <summary>
        /// Получить access токен по refresh-токену
        /// </summary>
        /// <param name="refreshToken_"></param>
        /// <returns></returns>
        public async Task<IAccessTokenResponse> GetAccessTokenAsync(string refreshToken_, CancellationToken cToken_)
        { 
            var refreshToken = getRefreshTokenFromStore(refreshToken_);

            //токен не найден, то токен невалиден
            if (refreshToken == null)
                throw new Exception("Refresh-токен не найден");

            //проверка токена
            if (refreshToken.ValidToOnUTC < DateTime.UtcNow)
                throw new Exception("Refresh-токен устарел");

            var user = await getUserAsync(refreshToken.UserId);
            if (user == null)
                throw new Exception($"Пользователь с кодом '{refreshToken.UserId}' не найден");



            AccessTokenResponseIn response = new AccessTokenResponseIn() { UserName = user.UserName };
            response.AccessToken = getAccessTokenFromCache(user);
            if (response.AccessToken != null)
                return response;

            var roles = await getRolesAsync(user).ToListAsync();
            var claims = await getClaimsAsync(user).ToListAsync();

            response.AccessToken = await _accessTokenGen.GenerateTokenAsync(user, roles, claims, cToken_);
            setAccessTokenToCache(user, response.AccessToken);
            return response;
        }


        private RefreshToken getRefreshTokenFromStore(string refreshToken_)
        {
            var key = string.Format(_jwtRefreshCacheKeyFormat, refreshToken_);

            RefreshToken refreshToken = null;
            bool isExistsInMemory = false;
            if (_memoryCache.TryGetValue(key, out refreshToken))
            {
                //из MemoryCache
                isExistsInMemory = true;    

            }
            else
            { 
                //из БД
                var rfshTknIdentity = _appDbContext.UserTokens.FirstOrDefault(rfrsh => 
                rfrsh.Value == refreshToken_ &&
                  rfrsh.Name ==  RefreshTokenOptions.Name &&
                  rfrsh.LoginProvider == RefreshTokenOptions.LoginProvider
                );
                
               

                if (rfshTknIdentity != null)
                    refreshToken = new RefreshToken()
                    {
                        UserId = rfshTknIdentity.UserId,
                        CreatedOnUTC = rfshTknIdentity.CreatedOnUTC,
                        Token = rfshTknIdentity.Value,
                        ValidToOnUTC = rfshTknIdentity.ValidToOnUTC
                    };

            }

            //Если токен найден(очевидно в БД), но по каким-то причинам его нет в memoryCache-  добавляем
            if (!isExistsInMemory && refreshToken != null)
                setRefreshTokenToCache(refreshToken);

            return refreshToken;


        }



        /// <summary>
        /// Берём Claims'ы пользователя
        /// </summary>
        /// <param name="user_"></param>
        /// <returns></returns>
        private async IAsyncEnumerable<Claim> getClaimsAsync(GUVUser user_) //To Do
        {
            var rolesStr = await _userManager.GetRolesAsync(user_);
            var roles = _roleManager.Roles.Where(rl => rolesStr.Contains(rl.Name!)).ToList();
            List<Claim> claims = new List<Claim>();
            foreach (var role in roles)
                claims.AddRange(await _roleManager.GetClaimsAsync(role));

            foreach (var claim in claims)
                yield return claim;
        }
        /// <summary>
        /// Берём роли пользователя
        /// </summary>
        /// <param name="user_"></param>
        /// <returns></returns>
        private async IAsyncEnumerable<GUVRole> getRolesAsync(GUVUser user_)
        {
            var rolesStr = await _userManager.GetRolesAsync(user_);
            var roles = _roleManager.Roles.Where(rl => rolesStr.Contains(rl.Name!));

            foreach (var role in roles)
                yield return role;
        }


        private void setAccessTokenToCache(GUVUser user_, JwtSecurityToken accessToken_)
        {
            string cacheKey = string.Format(_jwtAccessCacheKeyFormat, user_.UserName);

            _memoryCache.Set(cacheKey, accessToken_,
                new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = accessToken_.ValidTo
                }
                );
        }

        private JwtSecurityToken? getAccessTokenFromCache(GUVUser user_)
        {
            string cacheKey = string.Format(_jwtAccessCacheKeyFormat, user_.UserName);
            JwtSecurityToken? jwt = _memoryCache.Get<JwtSecurityToken>(cacheKey);
            return jwt;
        }


        private void setRefreshTokenToCache(RefreshToken refreshToken_)
        {
            string cacheKey = string.Format(_jwtRefreshCacheKeyFormat, refreshToken_.Token);

            _memoryCache.Set(cacheKey, refreshToken_,
                new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = refreshToken_.ValidToOnUTC
                }
                );

        }

      

        private async Task<GUVUser?> getUserAsync(int userId_)
        {
            return await _signInManager.UserManager.FindByIdAsync(userId_.ToString());
        }


        private void createOrUpdateRefreshTokenIntoDbForUser(GUVUser user_, RefreshToken refreshToken_, CancellationToken token_)
        {
            //Создаём/Обновляем refresh-токен в рамках одной транзакции
            using (var tran = _appDbContext.Database.BeginTransaction())
            {
                try
                {
                    var refreshTokenOld = _appDbContext.UserTokens.FirstOrDefault(tkn => tkn.UserId == user_.Id && tkn.Name == RefreshTokenOptions.Name);
                    //Если есть старый refresh-Токен - удаляем. 
                    if (refreshTokenOld != null)
                        _appDbContext.UserTokens.Remove(refreshTokenOld);

                    _appDbContext.UserTokens.Add(new GUVRefreshUserToken()
                    {
                        CreatedOnUTC = refreshToken_.CreatedOnUTC,
                        ValidToOnUTC = refreshToken_.ValidToOnUTC,
                        LoginProvider = RefreshTokenOptions.LoginProvider,
                        Name = RefreshTokenOptions.Name,
                        UserId = user_.Id,
                        Value = refreshToken_.Token
                    });

                    _appDbContext.SaveChanges();
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                }

            }

        }





        private class AccessRefreshResponseIn : IAccessRefreshTokensResponse
        {
            public JwtSecurityToken AccessToken { get; set; } 
            public RefreshToken RefreshToken { get; set; }
        }


        private class AccessTokenResponseIn : IAccessTokenResponse
        {
            public string UserName { get; set; }
            public JwtSecurityToken AccessToken { get; set; }
        }

    }
}
