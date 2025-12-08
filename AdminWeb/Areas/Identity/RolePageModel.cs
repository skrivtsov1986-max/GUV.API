using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AdminWeb.Areas.Identity
{
    public abstract class RolePageModel : BasePageModel
    {

        protected readonly SignInManager<GUVUser> _signInManager;
        protected readonly UserManager<GUVUser> _userManager;
        protected readonly IUserStore<GUVUser> _userStore;
        
        protected readonly RoleManager<GUVRole> _roleManager;
        protected readonly IRoleStore<GUVRole> _roleStore;
        private readonly ILogger<RolePageModel> _logger;

        public RolePageModel(
          UserManager<GUVUser> userManager,
          RoleManager<GUVRole> roleManager_,
          IUserStore<GUVUser> userStore_,
          IRoleStore<GUVRole> roleStore_,
          SignInManager<GUVUser> signInManager_,
            ILoggerFactory loggerFactory_
            ) : base(userManager, roleManager_, userStore_, roleStore_, signInManager_, loggerFactory_)
        {
            _userManager = userManager;
            _roleManager = roleManager_;
            _roleStore = roleStore_;
            _userStore = userStore_;
            _signInManager = signInManager_;
            _logger = loggerFactory_.CreateLogger<RolePageModel>();
        }

        [BindProperty]
        public string SelectedRoleId { get; set; } // Or int, Guid, etc., depending on your ID type

        public List<SelectListItem> Roles { get; set; } // To populate the dropdown

        

    }
}
