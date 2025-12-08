using Domain.Infrastructure;
using System.ComponentModel;

namespace WebApi.Model
{

    public class LoginRequestViewModel : ILoginRequest
    {
        public string UserName { get; set; } = "";

        [PasswordPropertyText]
        public string Password { get; set; } = "";
    }
}
