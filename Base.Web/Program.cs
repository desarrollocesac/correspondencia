using Base.Web.Data.Entities;
using Base.Web.Data.Seeds;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Base.Web
{
    public class Program
    {
        public async static Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var loggerFactory = services.GetRequiredService<ILoggerFactory>();
                var logger = loggerFactory.CreateLogger("app");
                
                try
                {
                    var userManager = services.GetRequiredService<UserManager<Usuario>>();
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                    await RolesDefault.SeedAsync(roleManager);
                    await UsuariosDefault.SeedUsuarioNormalAsync(userManager, roleManager);
                    await UsuariosDefault.SeedSuperAdminAsync(userManager, roleManager);
                    logger.LogInformation("Se han semprado los datos por default");
                    logger.LogInformation("Se ha iniciado la aplicacion");
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Se ha producido un error al semprar los datos");
                }
            }

            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
