using Intrastructure.Configuration;
using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Intrastructure
{
    public class ApplicationDbContext : IdentityDbContext<GUVUser, GUVRole
            , int
            , IdentityUserClaim<int>
            , IdentityUserRole<int>
            , IdentityUserLogin<int>
            , IdentityRoleClaim<int>
             , GUVRefreshUserToken>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
           // optionsBuilder.UseSqlServer("Data Source=192.168.22.222;User ID=sa; Password=Ingria1; Initial Catalog=testDB;Encrypt=Yes;TrustServerCertificate=Yes;Application Name=GUV.AdminWeb");

        }

        protected override void OnModelCreating(ModelBuilder builder_)
        {
            base.OnModelCreating(builder_);

            builder_.Entity<GUVRole>().ToTable("Role", "guv");
            builder_.Entity<GUVUser>().ToTable("User", "guv");
            builder_.Entity<IdentityUserRole<int>>().ToTable("UserRole", "guv");
            builder_.Entity<IdentityUserClaim<int>>().ToTable("UserClaim", "guv");
            builder_.Entity<IdentityUserLogin<int>>().ToTable("UserLogin", "guv");
            builder_.Entity<GUVRefreshUserToken>().ToTable("UserToken", "guv");
            builder_.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaim", "guv");

            builder_.ApplyConfiguration(new LoggingConfigurationMsSql());

        }
    }
}
