using Microsoft.EntityFrameworkCore;
using StudentPortal.Models.Authentication;

namespace StudentPortal.Extensions
{
    public static class EFCoreExtensions
    {


        public static IServiceCollection DatabaseConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<UserDbContext>(options =>
            {
                var ConnectionString = config.GetConnectionString("DefaultConnection");
                options.UseSqlServer(ConnectionString);
            });
            return services;
        }

    }
}
