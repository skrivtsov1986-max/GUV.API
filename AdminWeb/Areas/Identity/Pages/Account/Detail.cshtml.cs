using Intrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace AdminWeb.Areas.Identity.Pages.Account
{
    public class DetailModel : RolePageModel
    {
       
        private readonly ILogger<DetailModel> _logger;

        public DetailModel(
            UserManager<GUVUser> userManager,
            RoleManager<GUVRole> roleManager,
            IUserStore<GUVUser> userStore,
             IRoleStore<GUVRole> roleStore_,
            SignInManager<GUVUser> signInManager,
            ILoggerFactory loggerFactory_) : base(userManager, roleManager, userStore, roleStore_, signInManager, loggerFactory_)
        {
            _logger = loggerFactory_.CreateLogger<DetailModel>();
            
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string UserId { get; set; }
       

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            [Display(Name = "UserId")]
            public int UserId { get; set; }

            [Required]
            [Display(Name = "UserName")]
            public string UserName { get; set; }

            [Required]
            [Display(Name = "Organization")]
            public string Organization { get; set; }
            
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }


            public bool IsSystemUser { get; set; }

            [BindProperty]
            public string SelectedRoleId { get; set; } // Or int, Guid, etc., depending on your ID type

            public List<SelectListItem> Roles { get; set; } // To populate the dropdown


        }

        public bool IsSystemUser { get; set; }

        public async Task<IActionResult> OnPostEditAsync(int userId, string returnUrl = null)
        {


            var cToken = CancellationToken.None;

            var userName = Input.UserName;
            var email = Input.Email;
            var roleIdNew = Input.SelectedRoleId;

            var user = await getUserAsync(userId, cToken);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, $"Отсутствует пользователь с кодом '{userId}'");
                return Page();
            }
            user.Organization = Input.Organization;

            var roleOld = await getUserRoleWithoutExceptionAsync(user, cToken);
            var roleNew = await getRoleAsync(Convert.ToInt32(roleIdNew), cToken);

            await _userManager.SetEmailAsync(user, email);
            await _userManager.SetUserNameAsync(user, userName);

            if (roleOld == null)
                await _userManager.AddToRoleAsync(user, roleNew.Name);
            else if (roleOld.Id.ToString() != roleIdNew)
            {
                await _userManager.RemoveFromRoleAsync(user, roleOld.Name);
                await _userManager.AddToRoleAsync(user, roleNew.Name);
            }

           


            return Redirect(returnUrl);
        }


        public async Task<IActionResult> OnPostOpenAsync(int userId, string returnUrl = null)
        {
            var cToken = CancellationToken.None;
            this.UserId = userId.ToString();
            this.Input.UserId = userId;
            await loadUserDataToViewAsync(userId, cToken);
            return Page();
        }


        private async Task<IActionResult> loadUserDataToViewAsync(int userId_, CancellationToken cToken_) {

            try
            {
                var user = await getUserAsync(userId_, cToken_);
                
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, $"Отсутствует пользователь с кодом '{userId_}'");
                    return Page();
                }
                if (user.UserName != null)
                    this.Input.UserName = user.UserName;
                else
                {
                    ModelState.AddModelError(string.Empty, $"У пользователя c кодом = '{userId_}' значение поля UserName равно null");
                    return Page();
                }


                if (user.Organization != null)
                    this.Input.Organization = user.Organization;
                else
                    ModelState.AddModelError(string.Empty, $"У пользователя {user.UserName} значение поля Organization равно null");

                if (user.Email != null)
                    this.Input.Email = user.Email;
                else
                    ModelState.AddModelError(string.Empty, $"У пользователя {user.UserName} значение поля Email равно null");
                    

                var roles = await getAllRolesVMAsync(cToken_).ToListAsync();
                
                if (roles == null || roles.Count() == 0)
                    ModelState.AddModelError(string.Empty, $"В проекте нет ни одной роли пользователя");

                this.Roles = roles;

           
                var role = await getUserRoleAsync(user, cToken_);
                this.Input.SelectedRoleId = role.Id.ToString();
                this.IsSystemUser = user.IsSystemUser;
                return Page();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }

        }
    }
}
