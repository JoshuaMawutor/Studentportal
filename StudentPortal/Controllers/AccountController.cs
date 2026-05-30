using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StudentPortal.Models.Accounts;
using StudentPortal.Models.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;
        
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, 
            RoleManager<IdentityRole> roleManager ,IConfiguration config)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _config = config;
        }

        [HttpGet]
        public IActionResult Usercreation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Usercreation(AccountUserCreation model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var AuthName = await _userManager.FindByNameAsync(model.FirstName);
            var AuthEmail = await _userManager.FindByEmailAsync(model.Email);

            if (AuthName != null || AuthEmail != null)
            {
                ModelState.AddModelError("", $"The User {model.FirstName} or the Email {model.Email} already exist");
                return View(model);
            }

            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", $"{error.Description}");
                }
                
                return View(model);
               
            }
            if (model.Email.EndsWith(".uton"))
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
            else
            {
                await _userManager.AddToRoleAsync(user, model.status);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Details", "Portal");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDetails login)
        {
           
            var user = await _userManager.FindByEmailAsync(login.Email);
            var LogPassword = await _userManager.CheckPasswordAsync(user!, login.Password);

            if (user == null || !LogPassword)
            {
                ModelState.AddModelError(string.Empty, "Invalid Email or Password");
                return View("Login", login);
            }

            var Initiated = await _signInManager.PasswordSignInAsync(
                login.Email,
                login.Password,
                isPersistent: false,
                lockoutOnFailure: false
                );

           if (Initiated.Succeeded)
            {
                return RedirectToAction("Studentpage", "Portal");
            }
           if (Initiated.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "You're Logout, try again after 5 minutes");
                return View("Login", login);
            }

           if (Initiated.IsNotAllowed)
            {
                ModelState.AddModelError(string.Empty, "Not allowed to Login Now!");
                return View("Login", login);
            }

           return View("Login", login);
            //var token = TokenGenerator(user);
        }


        [HttpPost] 
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        
       

        //private string TokenGenerator(AppUser appuser)
        //{
        //    var claim = new List<Claim>()
        //    {
        //        new Claim(ClaimTypes.NameIdentifier, appuser.Id),
        //        new Claim(ClaimTypes.GivenName, appuser.FirstName),
        //        new Claim(ClaimTypes.Surname, appuser.LastName),
        //        new Claim(ClaimTypes.Email, appuser.Email !),
        //        new Claim(ClaimTypes.Role, "User")
        //    };

        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:secret"]!));

        //    var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        //    var token = new JwtSecurityToken
        //        (   issuer: _config["JWT:Issuer"],
        //             audience: _config["JWT:Audience"],
        //            claims: claim,
        //            expires: DateTime.UtcNow.AddDays(10),
        //            signingCredentials: cred
        //        );

        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}


        
    }  


}
