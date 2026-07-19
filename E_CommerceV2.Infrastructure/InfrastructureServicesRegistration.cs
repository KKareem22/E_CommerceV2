using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Domain.Contracts;
using E_CommerceV2.Infrastructure.Data;
using E_CommerceV2.Infrastructure.DataSeeding;
using E_CommerceV2.Infrastructure.Identity.Data;
using E_CommerceV2.Infrastructure.Identity.Entities;
using E_CommerceV2.Infrastructure.Identity.Services;
using E_CommerceV2.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace E_CommerceV2.Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
            });


            services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
            services.AddKeyedScoped<IDataSeeder, IdentityDataSeeder>("Identity");


            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IConnectionMultiplexer>(config => {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!);
            });
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddSingleton<ICacheRepository, CacheRepository>();
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<ITokenService, TokenService>();

            ///////////
            services.AddIdentityCore<ApplicationUser>()
               .AddRoles<IdentityRole>()
               .AddEntityFrameworkStores<StoreIdentityDbContext>();

            var JwtSettings = configuration.GetSection("JWT").Get<JwtSetting>()
                ?? throw new InvalidOperationException("Jwt Settings Is Missing");
            services.AddAuthentication(opts =>
            {
                //// Specify that JWT Bearer is the default scheme used to authenticate incoming requests.
                ///// Used to validate the JWT token on every incoming request.
                opts.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                // Specify that JWT Bearer is the default scheme used when an unauthenticated user
                // tries to access a protected endpoint (returns 401 Unauthorized).
                // Used to return 401 Unauthorized when authentication is required.
                opts.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(opt =>
                {
                    opt.SaveToken = true;
                    opt.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuer = true,
                        ValidIssuer = JwtSettings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = JwtSettings.Audience,
                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSettings.SecretKey)),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            return services;
        }




    }
}
