using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.ComponentModel.DataAnnotations;

namespace AdminWeb.Areas.Identity.Pages.Account
{
    public class ChangePasswordByAdminModel : BasePageModel
    {
        private readonly ILogger<ChangePasswordByAdminModel> _logger;

        public ChangePasswordByAdminModel(
            UserManager<GUVUser> userManager,
            RoleManager<GUVRole> roleManager,
            IUserStore<GUVUser> userStore,
             IRoleStore<GUVRole> roleStore_,
            SignInManager<GUVUser> signInManager,
            ILoggerFactory loggerFactory_) : base(userManager, roleManager, userStore, roleStore_, signInManager, loggerFactory_)
        {
            _logger = loggerFactory_.CreateLogger<ChangePasswordByAdminModel>();

        }

        public string ReturnUrl { get; set; }

        public string UserName { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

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
        public class InputModel
        {

            [Required]
            [StringLength(100, ErrorMessage = "Длина '{0}'  должна быть в диапазоне между {2} и {1}", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Новый пароль")]
            public string NewPassword { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Повторите новый пароль")]
            [Compare("NewPassword", ErrorMessage = "Пароли не совпадают")]
            public string ConfirmPassword { get; set; }

        }

        public async Task<IActionResult> OnGetAsync(int userId, string returnUrl = null)
        {
            try
            {
                var cToken = CancellationToken.None;
                var user = await getUserAsync(userId, cToken);
                if (user.UserName == null)
                {
                    ModelState.AddModelError(string.Empty, $"У пользователя c кодом '{userId}' не задан 'UserName'");
                    return Page();
                }

                UserName = user.UserName;
                return Page();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }



        public async Task<IActionResult> OnPostOpenAsync(int userId, string returnUrl = null)
        {

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(int userId, string returnUrl = null)
        {
            var cToken = CancellationToken.None;
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var user = await getUserAsync(userId, cToken);

                // Удаляем текущий пароль пользователя (если он существует)
                var removePasswordResult = await _userManager.RemovePasswordAsync(user);
                if (!removePasswordResult.Succeeded)
                {
                    return Page(); // Обработка ошибок при удалении пароля
                }
                var newPassword = Input.NewPassword;
                // Добавляем новый пароль
                var addPasswordResult = await _userManager.AddPasswordAsync(user, newPassword);
                if (addPasswordResult.Succeeded)
                {
                    // При необходимости можно обновить токены безопасности для выхода из системы на других устройствах
                    await _userManager.UpdateSecurityStampAsync(user);
                }

              
                _logger.LogInformation($"У пользователя {user.UserName} c кодом {user.Id} пароль успешно изменился");
                StatusMessage = "Пароль успешно изменился";


                return RedirectToPage();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }

      
    }
}
