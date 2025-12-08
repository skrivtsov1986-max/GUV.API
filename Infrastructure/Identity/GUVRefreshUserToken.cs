using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Intrastructure.Data
{
    [Table("UserToken", Schema = "guv")]
    public class GUVRefreshUserToken : IdentityUserToken<int>
    {

        public DateTime ValidToOnUTC { get; set; }
        public DateTime CreatedOnUTC { get; set; }
    }
}
