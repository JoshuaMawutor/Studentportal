namespace StudentPortal.Extensions
{
    public static class SwagggerExplorerExtensios
    {
        public static IServiceCollection BasicEFcoreService(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }

        public static WebApplication ConfigSwagger(this WebApplication web)
        {
            if (web.Environment.IsDevelopment())
            {
                web.UseSwagger();
                web.UseSwaggerUI();
            }

            return web;
        }

        public static WebApplication ConfigEnvironment(this WebApplication web)
        {
            if (!web.Environment.IsDevelopment())
            {
                web.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                web.UseHsts();
            }
            return web;
        }
    }
}
