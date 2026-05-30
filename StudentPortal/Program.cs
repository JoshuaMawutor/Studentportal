using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentPortal.Extensions;
using StudentPortal.Models.Authentication;
using System.Text;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllersWithViews();
builder.Services.DatabaseConfiguration(builder.Configuration)
                .BasicEFcoreService()
                .AddIdentity()
                .IdentityConfig()
                .ConfigureCookies();
                //.IdentityAuth(builder.Configuration);




var app = builder.Build();
app.ConfigSwagger();
app.ConfigEnvironment();


app.UseHttpsRedirection();
app.UseRouting();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();

//app.MapIdentityApi<AppUser>();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

    using (var scope = app.Services.CreateScope())
    {
            var rolemanager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var usermanager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    

            var Roles = new List<string> { "Admin", "Student", "Lecturer" };

            foreach (var role in Roles)
            {
                if (!await rolemanager.RoleExistsAsync(role))
                {
                    await rolemanager.CreateAsync(new IdentityRole(role));
                }
            }

            var AdminMail = "Admin@edu.gs";
            var password = "Admin2026";

            var email = await usermanager.FindByEmailAsync(AdminMail);

            
            if(email == null)
            {
             var user = new AppUser()
                 {
                 UserName = AdminMail,
                 Email = AdminMail,
                 FirstName = "Admin",
                 LastName = "Only"
             };
                await usermanager.CreateAsync(user, password);
                await usermanager.AddToRoleAsync(user, "Admin");
             }

            
    }


   


app.Run();
