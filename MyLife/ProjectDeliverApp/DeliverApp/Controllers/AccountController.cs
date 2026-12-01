using Microsoft.AspNetCore.Mvc;

namespace DeliverApp.Controllers
{
    public class AccountController : Controller
    {

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveSignUp(SignUpVM obj)
        {
            if (ModelState.IsValid) { 
               // save db 
               // cookies 

            }
            return View("SignUp",obj);
        }


    }
}
