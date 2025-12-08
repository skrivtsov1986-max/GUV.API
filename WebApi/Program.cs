using Asp.Versioning;
using Domain.Claims;
using Domain.Infrastructure;
using Domain.Repositories;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MsSql.Repositories;
using NLog;
using NLog.Web;
using System.Reflection;
using WebApi.Defaults;

using Intrastructure.Data;
using WebApi.Infrastructure;
using WebApi.Infrastructure.Jwt;
using WebApi.MsSql;
using WebApi.Defaults.Jwt;
using WebApi.Infrastructure.AutoMapper;
using MsSql.Repositories.Classes.Student;


internal class Program
{
    private static async Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource();

        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
        
        var guvConnectionString = builder.Configuration.GetConnectionString("GUVConnection") ?? throw new InvalidOperationException("Connection string 'GUVConnection' not found.");

        builder.Services.AddDbContext<GUVDbContext>(options =>
            options.UseSqlServer(guvConnectionString));
        
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();
        builder.Host.UseNLog();


        builder.Services.AddDefaultIdentity<GUVUser>()
            .AddRoles<GUVRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        
        builder.Services.AddMemoryCache();
        
        //ѕолитики безопасности
        builder.Services.AddDictionaryPolicies();
        builder.Services.AddStudentPolicies();
        builder.Services.AddPlanPolicies();

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {/*
            options.AddSecurityDefinition("Bearer",
                new OpenApiSecurityScheme()
                { 
                    Name= "Authorization",
                     Type = SecuritySchemeType.Http,
                      Scheme = "Bearer",
                      BearerFormat = "JWT",
                       In = ParameterLocation.Header,
                        Description = "¬ведите JWT токен (без слова Bearer)"

                });
            // “ребование авторизации по-умолчанию (можно мен€ть)
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });*/

            options.SwaggerDoc("v1", new OpenApiInfo() { Title = "WebApi v1", Version = "v1" });
            //options.SwaggerDoc("v2", new OpenApiInfo() { Title = "WebApi v2", Version = "v2" });


            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            options.IncludeXmlComments(xmlPath);
        });

        builder.Services.ConfigureMappingProfiles();
        builder.Services.AddTransient<AccessTokenGenerator>();
        builder.Services.AddTransient<RefreshTokenGenerator>();
        builder.Services.AddTransient<IJwtAccessRefreshService, JwtAccessRefreshService>();

        builder.Services.AddTransient<IDictionaryRepository, DictionaryRepository>();
        builder.Services.AddTransient<IStudentRepository, StudentRepository>();
        builder.Services.AddTransient<IPlanRepository, PlanRepository>();
        builder.Services.AddTransient<IJwtService>(
            sp => {
                
                var signManager = sp.GetService<SignInManager<GUVUser>>();
                var roleManager = sp.GetService<RoleManager<GUVRole>>();
                var memoryCache = sp.GetService<IMemoryCache>();

                var jwtService = new JwtService(signManager, roleManager);
                var jwtServiceMemoryCache = new JwtServiceMemoryCache(memoryCache, jwtService);
                return jwtServiceMemoryCache;
            }
            );
        

        //ƒобавл€ем поддержку версионировани€
        builder.Services.AddApiVersioning(options =>
        {
            //¬ерси€ API по умолчанию
            options.DefaultApiVersion = new ApiVersion(1);
            //ƒобавл€ем специальные HTTP-заголовки, в которых перечислены актуальные и устаревшие версии API
            options.ReportApiVersions = true;
            //»спользуем версию API по умолчанию, если клиент €вно не указал нужную ему
            options.AssumeDefaultVersionWhenUnspecified = true;
            //ќпредел€ем, что будем ожидать нужную версию API в самой строке запроса или в URL-сегменте
            options.ApiVersionReader = ApiVersionReader.Combine(
                new UrlSegmentApiVersionReader()
                );
        })
            //ѕодключаем поддержку MVC дл€ версионировани€ API
            .AddMvc()
            //ƒанный метод исправл€ет конечные маршруты и подставл€ет нужную версию API через параметр в маршруте.
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V";
                options.SubstituteApiVersionInUrl = true;
            });
      
        builder.Services.AddAuthorization();
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    // указывает, будет ли валидироватьс€ издатель при валидации токена
                    ValidateIssuer = true,
                    // строка, представл€юща€ издател€
                    ValidIssuer = AccessTokenOptions.Issurer,
                    // будет ли валидироватьс€ потребитель токена
                    ValidateAudience = true,
                    // установка потребител€ токена
                    ValidAudience = AccessTokenOptions.Audience,
                    //ƒопустимое отклонение от времени жизни
                    ClockSkew = TimeSpan.Zero,
                    // будет ли валидироватьс€ врем€ существовани€
                    ValidateLifetime = true,
                    // установка ключа безопасности
                    IssuerSigningKey = AccessTokenOptions.GetSymmetricSecurityKey(),
                    // валидаци€ ключа безопасности
                    ValidateIssuerSigningKey = true,
                };
            });

        

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            dbContext.Database.Migrate();
        }

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("../swagger/v1/swagger.json", "WebApi v1");
            //options.SwaggerEndpoint("../swagger/v2/swagger.json", "WebApi v2");
                
        });
        app.UseMiddleware<MaskedRequestBodyMiddleware>();


        // }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}