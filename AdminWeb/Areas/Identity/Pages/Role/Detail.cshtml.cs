using Domain.Claims;
using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Claims;

namespace AdminWeb.Areas.Identity.Pages.Role
{
    public class DetailModel : PageModel
    {
        private readonly SignInManager<GUVUser> _signInManager;
        private readonly UserManager<GUVUser> _userManager;
        private readonly IUserStore<GUVUser> _userStore;

        private readonly RoleManager<GUVRole> _roleManager;
        private readonly IRoleStore<GUVRole> _roleStore;

        private readonly IUserEmailStore<GUVUser> _emailStore;
        private readonly ILogger<DetailModel> _logger;

        public DetailModel(
           UserManager<GUVUser> userManager,
           RoleManager<GUVRole> roleManager_,
           IUserStore<GUVUser> userStore_,
           IRoleStore<GUVRole> roleStore_,
           SignInManager<GUVUser> signInManager_,
           ILogger<DetailModel> logger_)
        {
            _userManager = userManager;
            _roleManager = roleManager_;
            _roleStore = roleStore_;
            _userStore = userStore_;
            _signInManager = signInManager_;
            _logger = logger_;


        }
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public string RoleName { get; set; }

        [BindProperty]
        public List<RoleDetailModel.ClaimItem> Claims { get; set; }
        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public RoleDetailModel Input { get; set; }




        public async Task<IActionResult> OnPostEditAsync(int roleId, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            try
            {
                var role = await getRoleAsync(roleId, CancellationToken.None);
                await updateRoleAsync(role, CancellationToken.None);
                await updateRoleClaimsAsync(role, Claims, CancellationToken.None);

                Claims = await getClaimsViewModelAsync(roleId, CancellationToken.None).ToListAsync();

                return Redirect(returnUrl);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                _logger.LogError(ex.Message);
                return Page();
            }
        }


        public async Task<IActionResult> OnPostOpenAsync(int roleId, string returnUrl = null)
        {
            try
            {
                var role = await getRoleAsync(roleId, CancellationToken.None);
                RoleName = role.Name;

                Claims = await getClaimsViewModelAsync(roleId, CancellationToken.None).ToListAsync();

                return Page();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty,ex.Message);
                _logger.LogError(ex.Message);
                return Page();
            }
        }


        private async Task updateRoleAsync(GUVRole role_, CancellationToken cToken_)
        {
            role_.Name = Input.RoleName;
            await _roleManager.UpdateAsync(role_);
        
        }
        /// <summary>
        /// Обновить claims в хранилище у роли
        /// </summary>
        /// <param name="roleId_"></param>
        /// <param name="claimsToStore_"></param>
        /// <param name="cToken_"></param>
        /// <returns></returns>
        private async Task updateRoleClaimsAsync(GUVRole role_, IEnumerable<RoleDetailModel.ClaimItem> claimsToStore_, CancellationToken cToken_)
        {
            var claims = await getClaimsByRoleAsync(role_).ToListAsync();

            foreach (var claimToAdd in claimsToStore_.Where(cl => cl.IsChecked))
            {
                if (claims.FirstOrDefault(c => c.Type == claimToAdd.Name) == null)
                    await _roleManager.AddClaimAsync(role_, new Claim(claimToAdd.Name, "1"));
            }

            foreach (var claimToDelete in claimsToStore_.Where(cl => !cl.IsChecked))
            {
                var claim = claims.FirstOrDefault(c => c.Type == claimToDelete.Name);
                if (claim != null)
                    await _roleManager.RemoveClaimAsync(role_, claim);
            }
        }

        /// <summary>
        /// Получить данные viewModel по claims из хранилища
        /// </summary>
        /// <param name="roleId_"></param>
        /// <param name="cToken_"></param>
        /// <returns></returns>
        private async IAsyncEnumerable<RoleDetailModel.ClaimItem> getClaimsViewModelAsync(int roleId_, CancellationToken cToken_)
        {
            var role = await getRoleAsync(roleId_, CancellationToken.None);
            var claims = await getClaimsByRoleAsync(role).ToListAsync();

            List<Claim> claimsAll = new List<Claim>();
            claimsAll.AddRange(ClaimsHelper.GetPlans());
            claimsAll.AddRange(ClaimsHelper.GetDictionaries());
            claimsAll.AddRange(ClaimsHelper.GetStudents());

            var claimsModel = createClaimsModelView(claims, claimsAll);
            foreach (var claimVM in claimsModel)
                yield return claimVM;
        }


        private async Task<GUVRole> getRoleAsync(int roleId_, CancellationToken cToken_)
        {
            var role = await _roleManager.FindByIdAsync(roleId_.ToString());
            if (role != null)
                return role;
            else
                throw new Exception($"Не найдена роль с кодом '{roleId_}'");


        }
        private async IAsyncEnumerable<Claim> getClaimsByRoleAsync(GUVRole role_)
        {
            var claims = await _roleManager.GetClaimsAsync(role_);
            foreach (var claim in claims)
            {
                yield return claim;
            }
            
        }

        private IEnumerable<RoleDetailModel.ClaimItem> createClaimsModelView(IEnumerable<Claim> roleClaims_, IEnumerable<Claim> claimsAll_)
        {
            var result = new List<RoleDetailModel.ClaimItem>();

            foreach (var claim in claimsAll_)
            {
                var item = new RoleDetailModel.ClaimItem() { Name = claim.Type };
                if (roleClaims_.FirstOrDefault(clm => clm.Type == claim.Type && clm.Value == "1") != null)
                    item.IsChecked = true;
                else
                    item.IsChecked = false;
                result.Add(item);
            }
            return result;
        }




        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class RoleDetailModel
        {
            [Required]
            [Display(Name = "Код роли")]
            [BindProperty(SupportsGet = true)]
            public int RoleId { get; set; }
            [Display(Name = "Название")]
            public string RoleName { get; set; }

            [BindProperty(SupportsGet = true)]
            public IEnumerable<ClaimItem> Claims { get; set; } = new List<ClaimItem>();


            public class ClaimItem
            {
                [BindProperty(SupportsGet = true)]
                public bool IsChecked {get; set;}
                [BindProperty(SupportsGet = true)]
                public string Name { get; set;} = string.Empty;
            }

        }
    }
}
