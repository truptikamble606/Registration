using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Registration.Models;

namespace Registration.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        // LOGIN (GET)

       
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN (POST)

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(x => x.Username == username);
            // Assuming you have a User object after login validation
            HttpContext.Session.SetString("UserRole", user.Role);  // user.Role should be "Admin" for admins


            if (user == null)
            {
                TempData["msg"] = "User not found. Please create an account first.";
                return RedirectToAction("Register");
            }

            if (user.Password != password)
            {
                TempData["msg"] = "Incorrect password!";
                return View();
            }

            // ROLE BASED REDIRECTION
            if (user.Role == "Admin")
            {
                TempData["msg"] = "Welcome Admin!";
                // Redirect to Student Controller → Index Action
                return RedirectToAction("Index", "Student");
            }
            else
            {
                TempData["msg"] = "Login Successful!";
                return RedirectToAction("Index", "Home");
            }

        }

        // REGISTER (GET)
        public IActionResult Register()
        {
            return View();
        }


        // REGISTER (POST)
        [HttpPost]
        public IActionResult Register(User model)
        {
            // Check if username already exists
            var userExists = _context.Users.FirstOrDefault(x => x.Username == model.Username);

            if (userExists != null)
            {
                TempData["msg"] = "Username already exists!";
                return View(model);     // <-- Stay on register page & keep entered data
            }

            // Save new user
            _context.Users.Add(model);
            _context.SaveChanges();

            TempData["msg"] = "Account created successfully!";

            return RedirectToAction("Login");   // <-- Now redirect to Login only after SUCCESS
        }



        // FORGOT PASSWORD PAGE

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == email);

            if (user == null)
            {
                TempData["msg"] = "Email not found. Please enter a registered email.";
                return View();
            }

            // Later you can add real email sending here
            TempData["msg"] = "A password reset link has been sent to your email.";
            return View();
        }

    }

}
