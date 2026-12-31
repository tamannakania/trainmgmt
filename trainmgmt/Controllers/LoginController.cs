using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using trainmgmt.Models;

namespace trainmgmt.Controllers
{
    public class LoginController : Controller
    {
        private readonly TrainFormContext _formContext;

        public LoginController(TrainFormContext formContext)
        {
            _formContext = formContext;
        }

        // GET: Login/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Form r)
        {
            // STEP 1: Validate entered Email and DOB
            if (string.IsNullOrWhiteSpace(r.Email))
            {
                ViewBag.Error = "Please enter your registered email.";
                return View();
            }

            // STEP 2: Check Email and DOB in the existing form table
            Form? res = await _formContext.Forms
                .Where(rg => rg.Email == r.Email.Trim()
                          && rg.Dob == r.Dob)
                .FirstOrDefaultAsync();

            // STEP 3: Check whether passenger exists
            if (res != null)
            {
                // STEP 4: Store passenger details in session
                HttpContext.Session.SetInt32("Pnr", res.Pnr);

                HttpContext.Session.SetString(
                    "PassengerName", res.Fullname);

                HttpContext.Session.SetString(
                    "user", res.Email);

                // STEP 5: Redirect to Home page
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error =
                    "Invalid Email or Date of Birth. Please try again.";

                return View();
            }
        }

        // GET: Login/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}
