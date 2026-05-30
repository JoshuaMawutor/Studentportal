using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Models.Authentication;
using StudentPortal.Models.StudentPortal;
using System.Threading.Tasks;

namespace StudentPortal.Controllers
{
    public class PortalController : Controller
    {
        private readonly UserManager<AppUser> usermanager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserDbContext userDbContext;

        public PortalController(UserManager<AppUser> _usermanager, SignInManager<AppUser> 
            _signInManager, RoleManager<IdentityRole> _roleManager, UserDbContext _userDbContext)
        {
            usermanager = _usermanager;
            signInManager = _signInManager;
            roleManager = _roleManager;
            userDbContext = _userDbContext;
        }

        [Authorize(Roles = "Admin,Student")]
        public IActionResult Studentpage()
        {
            return View();
        }

        [Authorize(Roles = "Student")]
        [HttpGet]
        public async Task<IActionResult> Details()
        {
            var user = await usermanager.GetUserAsync(User);

            var model = new PersonaDetails
            {
                Firstname = user.FirstName,
                Lastname = user.LastName,
                Email = user.Email,
                UserId = user.Id
            };
            return View(model); 
        }


        [HttpPost]
        public  async Task<IActionResult> Details(PersonaDetails details)
        {

            if (!ModelState.IsValid)
            {
                return View(details);
            }
            var user = await usermanager.GetUserAsync(User);

            details.UserId = user.Id;

            await userDbContext.StudentDetails.AddAsync(details);
            await userDbContext.SaveChangesAsync();
            return RedirectToAction("Studentpage", "Portal");
        }

        [HttpGet]
        public async Task<IActionResult> Profiles()
        {
            var user = await usermanager.GetUserAsync(User); 
            var details = await userDbContext.StudentDetails.FirstOrDefaultAsync(d => d.UserId == user.Id );
            if (details == null)
            {
                return View();
            }
            return View(details);
        }
         
        [HttpGet]
        public async Task<IActionResult> EditProfiles(int id)
        {
            var user = await usermanager.GetUserAsync(User);
            var student = await userDbContext.StudentDetails.FirstOrDefaultAsync(d=> d.Id == id && d.UserId == user.Id);
            
            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfiles(PersonaDetails details)
        {   
            var user = await usermanager.GetUserAsync(User);
            var student = await userDbContext.StudentDetails.FirstOrDefaultAsync(d => d.Id == details.Id && d.UserId == user.Id);

            if (student == null)
            {
                return NotFound();
                
            }
            student.Id = details.Id;
            student.Firstname = details.Firstname;
            student.Lastname = details.Lastname;
            student.Email = details.Email;
            student.Phone = details.Phone;
            student.DOB = details.DOB;
            student.Nationality = details.Nationality;
            student.Address = details.Address;
            student.Guardian = details.Guardian;
            student.Religion = details.Religion;
            student.Program = details.Program;

            await userDbContext.SaveChangesAsync();

            return RedirectToAction("Profiles");
        }
    }
}
