using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentPortal.Models.Authentication;
using StudentPortal.Models.StudentPortal;

namespace StudentPortal.Controllers
{
    public class StudentController : Controller
    {
       
       
        public IActionResult PersonalDetaiils()
        {
            return View();
        }
    }
}
