using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdminWeb.Areas.Identity.Pages.Role
{
    public class ListModel : PageModel
    {
        private readonly SignInManager<GUVUser> _signInManager;
        private readonly UserManager<GUVUser> _userManager;
        private readonly IUserStore<GUVUser> _userStore;

        private readonly RoleManager<GUVRole> _roleManager;
        private readonly IRoleStore<GUVRole> _roleStore;

        private readonly IUserEmailStore<GUVUser> _emailStore;
        private readonly ILogger<ListModel> _logger;




        public ListModel(
           UserManager<GUVUser> userManager,
           RoleManager<GUVRole> roleManager_,
           IUserStore<GUVUser> userStore_,
           IRoleStore<GUVRole> roleStore_,   
           SignInManager<GUVUser> signInManager_,
           ILogger<ListModel> logger_)
        {
            _userManager = userManager;
            _roleManager = roleManager_;
            _roleStore = roleStore_;
            _userStore = userStore_;
            _signInManager = signInManager_;
            _logger = logger_;


        }

        public string ReturnUrl { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        public IEnumerable<RoleViewModel> Roles {get; set;}

        public string SubViewContent { get; set; }

        
        public async Task<IActionResult> OnGetAsync(string returnUrl = null)
        {
            var cToken = CancellationToken.None;
            ReturnUrl = returnUrl;
            var rolesVM = await getRolesViewModelAsync(cToken).ToListAsync();
            Roles = rolesVM;

            return Page();
        }


        private async IAsyncEnumerable<RoleViewModel> getRolesViewModelAsync(CancellationToken cToken_)
        {
            var roles = _roleManager.Roles.ToList();
            
            var rolesVM = new List<RoleViewModel>();
            foreach (var role in roles) {
                
                var claims = await _roleManager.GetClaimsAsync(role);

                var roleVM = new RoleViewModel()
                {
                    RoleId = role.Id,
                    RoleName = role.Name,
                    ClaimsCount = claims.Count()
                };

                yield return roleVM;
            }
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            CancellationToken cToken = CancellationToken.None;
            if (ModelState.IsValid)
            {
                var role = CreateRole();

                await _roleStore.SetRoleNameAsync(role, Input.RoleName, cToken);
                var result = await _roleManager.CreateAsync(role);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"User created a new role {Input.RoleName}");

                    var callbackUrl = Url.Page(Request.Scheme);
                    return RedirectToPage();
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                var rolesVM = await getRolesViewModelAsync(cToken).ToListAsync();
                Roles = rolesVM;
            }
            else
            {
                var rolesVM = await getRolesViewModelAsync(cToken).ToListAsync();
                Roles = rolesVM;
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        public async Task<IActionResult> OnPostDelete(int id)
        {

            var role  = await _roleManager.FindByIdAsync(id.ToString());
            if (role != null)
            {

                var result =  await _roleManager.DeleteAsync(role);
                if (result.Succeeded)
                {
                    return RedirectToPage();
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            else
                ModelState.AddModelError(string.Empty, $"Роль с кодом '{id}' не найдена");

            return Page();
        }

        private GUVRole CreateRole()
        {
            try
            {
                var role = Activator.CreateInstance<GUVRole>();
                role.ConcurrencyStamp = Guid.NewGuid().ToString();
                return role;
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(GUVRole)}'. " +
                    $"Ensure that '{nameof(GUVRole)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Role/List.cshtml");
            }
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            [Required]
            [Display(Name = "Название")]
            public string RoleName { get; set; }
         
            
            
        }


        public class RoleViewModel
        { 
            public int RoleId { get; set; }
            public string RoleName { get; set; }
            public int ClaimsCount { get; set; }


        }
    }
}
