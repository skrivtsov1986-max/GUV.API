using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Infrastructure
{
    public class RefreshToken
    {
        public int UserId { get; set; }

        public string Token { get; set; } = "";

        public DateTime CreatedOnUTC { get; set; }

        public DateTime ValidToOnUTC { get; set; }
    }
}
