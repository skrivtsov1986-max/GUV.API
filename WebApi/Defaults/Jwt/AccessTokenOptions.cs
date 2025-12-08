using Infrastructure;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace WebApi.Defaults.Jwt
{
    public class AccessTokenOptions
    {

        public const string Issurer = GlobalSettings.Company; // издатель токена
        public const string Audience = "ВУЗ"; // потребитель токена
        const string Key = "268d04a3-3a87-431e-80d4-b18c13d421b9";   // ключ для шифрации

        public const string SecurityAlgorithm = SecurityAlgorithms.HmacSha256;
        public const long Ticks = 10L * 1000L * 1000L * 60L * 15L; //15 минут Prod
        /// <summary>
        /// Время жизни Jwt(1 тик = 100 наносекунд)
        /// </summary>
        //public const long Ticks = 10L * 1000L * 1000L * 60L * 5L ; //5 минут (debug)

       


        public static SymmetricSecurityKey GetSymmetricSecurityKey() =>
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));

    }
}
