using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ElevateWorkForceSolutions.Controllers
{
    public class JobSeekerController : Controller
    {
        // GET: /<controller>/
        [Authorize(Roles = "JobSeeker")]
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult JobLists()
        {
            return RedirectToAction("Joblists", "Job");
        }

        public IActionResult Applicationstatus()
        {
            return RedirectToAction("Applicaions", "Application");
        }


        public IActionResult Profile()
        {
            return RedirectToAction("EditProfile", "Profile");
        }


    }
}

