namespace WebApi.Defaults.Jwt
{
    public class RefreshTokenOptions
    {


        /// <summary>
        /// Значение в колонке (Name) для Refresh-токена в автогенерируемой таблице для хранения токенов(AspNet.Core)
        /// </summary>
        public const string Name = "Refresh";
        /// <summary>
        /// Время жизни Refresh токена (1 тик = 100 наносекунд)
        /// </summary>
        //public const long RefreshTokenTicks = 10L * 1000L * 1000L * 60L * 60L * 24L * 180; //180 дней (Prod)
        public const long RefreshTokenTicks = 10L * 1000L * 1000L * 60L * 30L; //30 минут (debug)

        /// <summary>
        /// Значение в колонке (LoginProvider) для Refresh-токена в автогенерируемой таблице для хранения токенов(AspNet.Core)
        /// </summary>
        public const string LoginProvider = "AspNetCore_Default";
    }
}
