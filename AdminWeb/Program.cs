
using AdminWeb.Defaults;
using Intrastructure;
using Intrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NLog.Web;

using var cts = new CancellationTokenSource();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<GUVUser>()
    .AddRoles<GUVRole>()
    .AddUserManager<UserManager<GUVUser>>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

//Из-за этого: Identity.Application was not authenticated. Failure message: Unprotect ticket failed - ошибка!!!
builder.Services.ConfigureApplicationCookie(
    opts =>
    {
        opts.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        opts.LoginPath = "/Identity/Account/Login";
        opts.AccessDeniedPath = "/Identity/Account/AccessDenied";
        opts.SlidingExpiration = true;
    }
    );

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Host.UseNLog();


builder.Services.AddRazorPages();

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{

    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
    await scope.AddDefaultRolesAsync(cts.Token);
    await scope.AddDefaultUsersAsync(cts.Token);

}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    //app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
