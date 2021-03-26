using AspNetCoreHero.ToastNotification;
using Base.Web.Contracts;
using Base.Web.Data;
using Base.Web.Data.Entities;
using Base.Web.Services;
using Base.Web.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Base.Web.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureLoggerService(this IServiceCollection services) =>
            services.AddScoped<ILoggerManager, LoggerManagerService>();

        public static void ConfigureMysqlContext(this IServiceCollection services,
            IConfiguration configuration) => services.AddDbContextPool<BaseContext>(options => options
                                    .UseMySql(configuration.GetConnectionString("DefaultConnection")));

        public static void ConfigureIdentity(this IServiceCollection services)
        {
            //var builder = services.AddIdentityCore<Usuario>(opts =>
            //{
            //    opts.Password.RequireDigit = false;
            //    opts.Password.RequireLowercase = false;
            //    opts.Password.RequireUppercase = false;
            //    opts.Password.RequireNonAlphanumeric = false;
            //    opts.Password.RequiredLength = 6;
            //    opts.User.RequireUniqueEmail = true;
            //});

            //builder = new IdentityBuilder(builder.UserType, typeof(IdentityRole),
            //    builder.Services);
            //builder.AddEntityFrameworkStores<BaseContext>()
            //    .AddDefaultTokenProviders();

            services.AddIdentity<Usuario, IdentityRole>(opts => {
                opts.Password.RequireDigit = false;
                opts.Password.RequireLowercase = false;
                opts.Password.RequireUppercase = false;
                opts.Password.RequireNonAlphanumeric = false;
                opts.Password.RequiredLength = 6;
                opts.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<BaseContext>().AddDefaultTokenProviders();
        }

        public static void ConfigurePermisos(this IServiceCollection services)
        {
            services.AddSingleton<IAuthorizationPolicyProvider, PermisoPolicyProvider>();
            services.AddScoped<IAuthorizationHandler, PermisoAuthorizationHandler>();
        }

        public static void ConfigureNotifications(this IServiceCollection services)
        {
            services.AddNotyf(config => { config.DurationInSeconds = 3; config.IsDismissable = true; config.Position = NotyfPosition.TopRight; });
        }

        

    }
}
