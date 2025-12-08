using Domain.Claims;
using Infrastructure;
using Intrastructure;
using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AdminWeb.Defaults
{


    public static class GuvSettings
    {
        public async static Task AddDefaultUsersAsync(this IServiceScope scope_, CancellationToken token_)
        {
            var userManager = scope_.ServiceProvider.GetRequiredService<UserManager<GUVUser>>();
            var userStore = scope_.ServiceProvider.GetRequiredService<IUserStore<GUVUser>>();
            var dbContext = scope_.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await addDefaultUserAsync(userManager, userStore, "Administrator", "p12345Q!", token_,GlobalSettings.Company, new List<string>() { "admin" }, true, false);
            await addDefaultUserAsync(userManager, userStore, "Security", "p12345Q!", token_, GlobalSettings.Company, new List<string>() { "security" }, true,false);
            await addDefaultUserAsync(userManager, userStore, "debugUser", "p12345Q!", token_, GlobalSettings.Company, new List<string>() { "debug" }, true, true);
        }

        public async static Task AddDefaultRolesAsync(this IServiceScope scope_, CancellationToken token_)
        {
            var roleManager = scope_.ServiceProvider.GetRequiredService<RoleManager<GUVRole>>();
            
            await addDefaultRoleAsync(roleManager, "user", null, token_);
            await addDefaultRoleAsync(roleManager, "admin", null, token_);
            await addDefaultRoleAsync(roleManager, "security", null, token_);
            await addDefaultRoleAsync(roleManager, "debug", getClaimsDebug(), token_);
        }

        private static IEnumerable<Claim> getClaimsDebug()
        { 
            var claims = new List<Claim>();
            claims.Add(new Claim($"{EntityClaims.Dictionary}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.FormOfEducation}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Faculty}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Chair}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Speciality}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Specialization}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.ForeignLanguage}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Group}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.Discipline}", "1"));
            claims.Add(new Claim($"{EntityClaims.Dictionary}_{DictionaryClaims.KindOfWork}", "1"));
            claims.Add(new Claim($"{EntityClaims.Student}", "1"));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Rating}", "1"));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Student}", "1"));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Mark}", "1"));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.Order}", "1"));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.QualificationWorks}", "1"));
            claims.Add(new Claim($"{EntityClaims.Student}_{StudentClaims.StudFogeignLanguages}", "1"));
            return claims;
        }


        private async static Task addDefaultUserAsync(
            UserManager<GUVUser> userManager_,
            IUserStore<GUVUser> userStore_,
            string userName_, string password_,
            CancellationToken token_,
            string organization_,
            IEnumerable<string> roles_ = null,
            bool isSystemUser_ = false,
            bool isInner_ = false
             
            )
        {
            var user = await userManager_.FindByNameAsync(userName_);
            if (user == null)
            {
                var guvUser = new GUVUser()
                {
                    IsSystemUser = isSystemUser_,
                    IsInnerUser = isInner_,
                    Organization = organization_
                };
                await userStore_.SetUserNameAsync(guvUser, userName_, token_);
                
                var result = await userManager_.CreateAsync(guvUser, password_);

                if (roles_ != null)
                    foreach (var role in roles_)
                        await userManager_.AddToRoleAsync(guvUser, role);

                user = guvUser;
            }
            
        }

        

        private async static Task addDefaultRoleAsync(
           RoleManager<GUVRole> roleManager_,
           string roleName_, IEnumerable<Claim> claims_,
            CancellationToken token_
            )
        {
                var role = await roleManager_.FindByNameAsync(roleName_);
                if (role == null)
                {
                    var guvRole = new GUVRole() { Name = roleName_, ConcurrencyStamp = Guid.NewGuid().ToString() };
                    
                    var result = await roleManager_.CreateAsync(guvRole);

                    if (result.Succeeded && claims_ != null)
                        foreach (var claim in claims_)
                            await roleManager_.AddClaimAsync(guvRole, claim);
                }



        }
    }
}
