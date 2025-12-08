using Domain.Infrastructure;

namespace WebApi.Model
{
    public class AuthResponseViewModel
    {
        public string UserName { get; set; }

        public AccessTokenViewModel Access { get; set; }

        public RefreshTokenViewModel Refresh { get; set; }

    }

    public class AccessTokenResponseViewModel
    {
        public string UserName { get; set; }

        public AccessTokenViewModel Access { get; set; }

    }


    public class AccessTokenViewModel
    {
        public string Token { get; set; } = "";

        public DateTime ValidTo { get; set; }

    }

    public class RefreshTokenViewModel
    {
        public string Token { get; set; } = "";

        public DateTime CreatedOnUTC { get; set; }

        public DateTime ValidToOnUTC { get; set; }
    }



}
