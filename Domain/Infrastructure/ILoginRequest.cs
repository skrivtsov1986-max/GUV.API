using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Infrastructure
{
    public interface ILoginRequest
    {
        string UserName { get; set; }

        [PasswordPropertyText]
        string Password { get; set; }
    }
}
