using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ElevateWorkForceSolutions.Data;
using ElevateWorkForceSolutions.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;


// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ElevateWorkForceSolutions.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /<controller>/
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // Return to login view if validation fails
            }

            // Check if user exists in the database
            var user = _db.AllRegistrations
                .FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model); // Return login page with error message
            }

            // Create authentication claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = true };

            // Sign in user
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity), authProperties);

            // Redirect based on Role
            if (user.Role == "JobSeeker")
            {
                return RedirectToAction("Dashboard", "JobSeeker");
            }
            else if (user.Role == "Company")
            {
                return RedirectToAction("Dashboard", "Company");
            }

            ModelState.AddModelError("", "Invalid role. Please contact support.");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }




        public IActionResult Register()
        {
            return View();
        }
           [HttpPost]
           public ActionResult Register(Register model)
            {
            if (!ModelState.IsValid)
            {
                return View(model); // Return the view with validation errors
            }

            // Check if Password and ConfirmPassword match manually
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Password and Confirm Password do not match.");
                return View(model);
            }
            
            // Proceed with registration only if validation passes
            var user = new Register
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password, // Hash before saving
                Role = model.Role
            };
            
            _db.AllRegistrations.Add(user);
            _db.SaveChanges();
            return RedirectToAction("Login");
        }
    }
}

