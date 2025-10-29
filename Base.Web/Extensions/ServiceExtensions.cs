using AspNetCoreHero.ToastNotification;
using Base.Web.Contracts;
using Base.Web.Data;
using Base.Web.Data.Entities;
using Base.Web.Services;
using Base.Web.Utilities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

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

            services.AddIdentity<Usuario, IdentityRole>(opts =>
            {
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
            services.AddAuthorization(options =>
            {
                //Modulo Documento
                options.AddPolicy("Ver_Asiento", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Asiento_Ver"));

                options.AddPolicy("Crear_Asiento", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Asiento_Crear"));

                options.AddPolicy("Editar_Asiento", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Asiento_Editar"));

                options.AddPolicy("Eliminar_Asiento", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Asiento_Eliminar"));

                //Modulo Tipo_Documento
                options.AddPolicy("Ver_Tipo_Documento", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Tipo_Documento_Ver"));

                options.AddPolicy("Crear_Tipo_Documento", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Tipo_Documento_Crear"));

                options.AddPolicy("Editar_Tipo_Documento", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Tipo_Documento_Editar"));

                options.AddPolicy("Eliminar_Tipo_Documento", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Tipo_Documento_Eliminar"));

                //Modulo Remitente
                options.AddPolicy("Ver_Remitente", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Remitente_Ver"));

                options.AddPolicy("Crear_Remitente", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Remitente_Crear"));

                options.AddPolicy("Editar_Remitente", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Remitente_Editar"));

                options.AddPolicy("Eliminar_Remitente", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SGAC_Remitente_Eliminar"));

            });
        }

        public static void ConfigureNotifications(this IServiceCollection services)
        {
            services.AddNotyf(config => { config.DurationInSeconds = 3; config.IsDismissable = true; config.Position = NotyfPosition.TopRight; });
        }

        public static void ConfigurePga(this IServiceCollection services)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = "Cookies";
                options.DefaultChallengeScheme = "oidc";
            })
            .AddCookie("Cookies")
            .AddOpenIdConnect("oidc", options =>
            {

                //options.Authority = "https://pga.appcesac.com/";
                options.Authority = "https://pga.cesac.mil.do/";

                options.ClientId = "sistema_correspondencia_cesac";
                options.ClientSecret = "secreto-sistema-correspondencia-cesac*";

                options.ResponseType = OpenIdConnectResponseType.Code;

                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("profile");

                options.Scope.Add("Nombre");
                options.ClaimActions.MapJsonKey("Nombre", "Nombre");

                // Agregar scope de una api
                options.Scope.Add("api_permisos");
                options.Scope.Add("offline_access");

                options.SaveTokens = true;

                options.GetClaimsFromUserInfoEndpoint = true;
            });


            //services.AddAuthentication(options =>
            //{
            //    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            //    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            //})
            //.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            //{
            //    options.AccessDeniedPath = "/Auth/Logout";
            //})
            //.AddCookie(IdentityConstants.ApplicationScheme)
            //.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
            //{
            //    options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;

            //    options.Authority = "https://pga.appcesac.com/";

            //    options.ClientId = "sistema_correspondencia_cesac";
            //    options.ClientSecret = "secreto-sistema-correspondencia-cesac*";
            //    options.ResponseType = OpenIdConnectResponseType.Code;

            //    options.Scope.Add("roles");
            //    options.Scope.Add("permisos");

            //    options.SaveTokens = true;

            //    options.GetClaimsFromUserInfoEndpoint = true;

            //    //Quitar claims para que el token sea mas liviano
            //    options.ClaimActions.Remove("aud");
            //    options.ClaimActions.DeleteClaim("sid");
            //    options.ClaimActions.DeleteClaim("ipd");

            //    //Para que se puedan usar los roles
            //    //options.ClaimActions.MapUniqueJsonKey("role", "role"); - Se usar cuando solo se va a usar una vez
            //    options.ClaimActions.MapJsonKey("role", "role");
            //    options.ClaimActions.MapJsonKey("permiso", "permiso");

            //    options.TokenValidationParameters = new TokenValidationParameters
            //    {
            //        NameClaimType = "given_name",
            //        RoleClaimType = "role",
            //    };
            //});
        }

    }
}
