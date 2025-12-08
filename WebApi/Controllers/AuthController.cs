using Asp.Versioning;
using Domain.Infrastructure;
using Humanizer;
using Intrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApi.Defaults;
using WebApi.Infrastructure;
using WebApi.Model;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiVersion(1)]
    public class AuthController : Controller
    {

        private readonly IJwtService _jwtService = null;
        private readonly IJwtAccessRefreshService _jwtAccessRefreshService = null;
        private readonly ILogger _logger;


        public AuthController(
              ILoggerFactory loggerFactory_,
            IJwtAccessRefreshService jwtAccessRefreshService_,
            IJwtService jwtService_,
            SignInManager<GUVUser> signInManager_,
            RoleManager<GUVRole> roleManager_
            )
        {
            _jwtAccessRefreshService = jwtAccessRefreshService_;
            _jwtService = jwtService_;
            _logger = loggerFactory_.CreateLogger("DbLogger");
        }


        /// <summary>
        /// Получить access и refresh токены
        /// </summary>
        /// <param name="loginData_"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Login")]
        [ApiVersion(1)]
        public async Task<IActionResult> GetLogin([FromBody] LoginRequestViewModel loginData_)
        {
            try
            {
                _logger.LogInformation("login");
                var tokens = await _jwtAccessRefreshService.LoginAsync(loginData_, CancellationToken.None);

                var token = new JwtSecurityTokenHandler().WriteToken(tokens.AccessToken);

                AuthResponseViewModel response = new()
                {
                    UserName = loginData_.UserName,
                    Access = new AccessTokenViewModel()
                    {
                        Token = token,
                        ValidTo = tokens.AccessToken.ValidTo
                    },
                    Refresh = new RefreshTokenViewModel()
                    {
                        Token = tokens.RefreshToken.Token,
                        CreatedOnUTC = tokens.RefreshToken.CreatedOnUTC,
                        ValidToOnUTC = tokens.RefreshToken.ValidToOnUTC
                    }
                };

                return Ok(response);


            }
            catch (UnauthorizedAccessException unAuthex)
            {
                return Unauthorized(unAuthex.Message);
            }
            catch ( Exception ex ) 
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }


        /// <summary>
        /// Получить access токен по refresh токену
        /// </summary>
        /// <param name="refreshTokenData_"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetAccessToken")]
        [ApiVersion(1)]
        public async Task<IActionResult> GetAccessToken([FromBody] RefreshTokenRequestViewModel refreshTokenData_)
        {
            try
            {
                var jwtResult = await _jwtAccessRefreshService.GetAccessTokenAsync(refreshTokenData_.RefreshToken, CancellationToken.None);

                var token = new JwtSecurityTokenHandler().WriteToken(jwtResult.AccessToken);

                AccessTokenResponseViewModel response = new()
                {
                    UserName = jwtResult.UserName,
                    Access = new AccessTokenViewModel()
                    {
                        Token = token,
                        ValidTo = jwtResult.AccessToken.ValidTo
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);


            }
        }


    }
}

