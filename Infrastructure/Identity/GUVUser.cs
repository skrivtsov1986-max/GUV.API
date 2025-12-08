using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Intrastructure.Data
{
    public class GUVUser : IdentityUser<int>
    {


        [MaxLength(512)]
        public string? Organization { get; set; }

        public bool IsSystemUser { get; set; } = false;


        public bool IsInnerUser { get; set; } = false;
    }
}
