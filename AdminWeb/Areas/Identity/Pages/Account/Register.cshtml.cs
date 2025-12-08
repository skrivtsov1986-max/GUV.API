// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using Intrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;

namespace AdminWeb.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<GUVUser> _signInManager;
        private readonly UserManager<GUVUser> _userManager;
        private readonly RoleManager<GUVRole> _roleManager;
        private readonly IUserStore<GUVUser> _userStore;
        private readonly IUserEmailStore<GUVUser> _emailStore;
        private readonly ILogger _logger;
        private readonly IEmailSender _emailSender;

        public RegisterModel(
            UserManager<GUVUser> userManager,
            RoleManager<GUVRole> roleManager,
            IUserStore<GUVUser> userStore,
            SignInManager<GUVUser> signInManager,
            //ILogger<RegisterModel> logger,
            ILoggerFactory loggerFactory_,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _userStore = userStore;
            _roleManager = roleManager;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = loggerFactory_.CreateLogger("FileLogger");
            _emailSender = emailSender;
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


        public IList<UserModelView> Users { get; set; }

        public IList<SelectListItem> Roles { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            [Display(Name = "Код пользователя")]
            public int UserId { get; set; }

            [Required]
            [Display(Name = "Логин")]
            [DataType(DataType.Text)]
            public string UserName { get; set; }
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Required]
            [Display(Name = "Организация")]
            public string Organization { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "Длина '{0}'  должна быть в диапазоне между {2} и {1}", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Пароль")]
            public string Password { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [DataType(DataType.Password)]
            [Display(Name = "Повторите пароль")]
            [Compare("Password", ErrorMessage = "Пароли не совпадают")]
            public string ConfirmPassword { get; set; }

            [BindProperty]
            public string SelectedRoleId { get; set; } // Or int, Guid, etc., depending on your ID type

            public List<SelectListItem> Roles { get; set; } // To populate the dropdown

        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            var cToken = CancellationToken.None;

            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            Users = await getUsersVMAsync(cToken).ToArrayAsync();
            Roles = await getAllRolesVMAsync(cToken).ToArrayAsync();

        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            var cToken = CancellationToken.None;
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = CreateUser();


                
                await _userStore.SetUserNameAsync(user, Input.UserName, cToken);
                await _emailStore.SetEmailAsync(user, Input.Email, cToken);

                user.Organization = Input.Organization;

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    var role = await _roleManager.FindByIdAsync(Input.SelectedRoleId);
                    await _userManager.AddToRoleAsync(user, role.Name);

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme);

                    await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                        $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            Users = await getUsersVMAsync(cToken).ToArrayAsync();
            Roles = await getAllRolesVMAsync(cToken).ToArrayAsync();
            // If we got this far, something failed, redisplay form
            return Page();
        }


        public async Task<IActionResult> OnPostDeleteAsync(int userId, string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            var user = await _userManager.FindByIdAsync(userId.ToString());
            await _userManager.DeleteAsync(user);


            return Redirect(returnUrl);
        }

        private GUVUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<GUVUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(GUVUser)}'. " +
                    $"Ensure that '{nameof(GUVUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<GUVUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<GUVUser>)_userStore;
        }


        private async IAsyncEnumerable<UserModelView> getUsersVMAsync(CancellationToken cToken_)
        {
            var users = _userManager.Users.Where(usr => !usr.IsInnerUser).ToList();

            var usersVM = new List<UserModelView>();
            foreach (var user in users)
            {
                var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
                var userVM = new UserModelView() { 
                    Id = user.Id
                    , UserName = user.UserName
                    , Organization = user.Organization ?? "-"
                    , RoleName = role ?? "-" 
                    , IsSystemUser = user.IsSystemUser
                    , IsInnerUser  = user.IsInnerUser
                };
                yield return userVM;
            }
        }

        private async IAsyncEnumerable<SelectListItem> getAllRolesVMAsync(CancellationToken cToken_)
        {
            _logger.LogInformation("list roles");
            var roles = _roleManager.Roles.ToList();

            var rolesVM = new List<SelectListItem>();
            foreach (var role in roles)
            {
                var roleVM = new SelectListItem() {  Value = role.Id.ToString(),  Text = role.Name};


                yield return roleVM;
            }

        }
        
        public class UserModelView
        { 
            public int Id { get; set; } 

            public string UserName { get; set; }

            public string RoleName { get; set; }
        
            public string Organization { get; set; }

            public bool IsSystemUser { get; set; }

            public bool IsInnerUser { get; set; }

        }
    }
}
