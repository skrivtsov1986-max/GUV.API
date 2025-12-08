using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AdminWeb.Areas.Identity
{
    public abstract class BasePageModel : PageModel
    {
        protected readonly SignInManager<GUVUser> _signInManager;
        protected readonly UserManager<GUVUser> _userManager;
        protected readonly IUserStore<GUVUser> _userStore;

        protected readonly RoleManager<GUVRole> _roleManager;
        protected readonly IRoleStore<GUVRole> _roleStore;
        private readonly ILogger<BasePageModel> _logger;


        public BasePageModel(
          UserManager<GUVUser> userManager,
          RoleManager<GUVRole> roleManager_,
          IUserStore<GUVUser> userStore_,
          IRoleStore<GUVRole> roleStore_,
          SignInManager<GUVUser> signInManager_,
            ILoggerFactory loggerFactory_
            )
        {
            _userManager = userManager;
            _roleManager = roleManager_;
            _roleStore = roleStore_;
            _userStore = userStore_;
            _signInManager = signInManager_;
            _logger = loggerFactory_.CreateLogger<BasePageModel>();
        }


        protected async IAsyncEnumerable<SelectListItem> getAllRolesVMAsync(CancellationToken cToken_)
        {
            var roles = await _roleManager.Roles.ToListAsync(cToken_);

            var rolesVM = new List<SelectListItem>();
            foreach (var role in roles)
            {
                var roleVM = new SelectListItem() { Value = role.Id.ToString(), Text = role.Name };


                yield return roleVM;
            }

        }


        protected async Task<GUVRole> getRoleAsync(int roleId_, CancellationToken cToken_)
        {
            var role = await _roleManager.FindByIdAsync(roleId_.ToString());
            if (role != null)
                return role;
            else
                throw new Exception($"Не найдена роль с кодом '{roleId_}'");


        }

        protected async Task<GUVUser> getUserAsync(int userId_, CancellationToken cToken_)
        {
            var user = await _userManager.FindByIdAsync(userId_.ToString());
            if (user != null)
                return user;
            else
                throw new Exception($"Не найден пользователь с кодом '{userId_}'");


        }
        protected async Task<GUVRole> getUserRoleAsync(GUVUser user, CancellationToken cToken)
        {
            var userRoles = await _userManager.GetRolesAsync(user);


            if (userRoles == null || userRoles.Count == 0)
            {
                throw new Exception($"У пользователя '{user.UserName}' отсутствуют роли");
            }
            if (userRoles != null && userRoles.Count() > 1)
                throw new Exception($"У пользователя '{user.UserName}'  {userRoles.Count()} роли. Должна быть только одна");

            if (userRoles[0] == null)
                throw new Exception($"Проверьте значение роли в таблице guv.Role для пользователя с кодом '{user.Id}'");
            var role = await _roleManager.FindByNameAsync(userRoles[0]);

            if (role == null)
                throw new Exception($"Не найдена роль с именем '{userRoles[0]}'");
            return role;
        }
        protected async Task<GUVRole> getUserRoleWithoutExceptionAsync(GUVUser user, CancellationToken cToken)
        {
            var userRoles = await _userManager.GetRolesAsync(user);


            if (userRoles == null || userRoles.Count == 0)
                return null;

            if (userRoles != null && userRoles.Count() > 1)
                throw new Exception($"У пользователя '{user.UserName}'  {userRoles.Count()} роли. Должна быть только одна. Изменить через интерфейс невозможно. Обратитесь к администратору");

            if (userRoles[0] == null)
                throw new Exception($"Проверьте значение роли в таблице guv.Role для пользователя с кодом '{user.Id}'");
            var role = await _roleManager.FindByNameAsync(userRoles[0]);

            if (role == null)
                throw new Exception($"Не найдена роль с именем '{userRoles[0]}'");
            return role;
        }


    }
}
