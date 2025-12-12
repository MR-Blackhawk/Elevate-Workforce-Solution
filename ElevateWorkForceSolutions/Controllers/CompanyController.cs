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
    public class CompanyController : Controller
    {
        // GET: /<controller>/
        [Authorize(Roles = "Company")]
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult PostJob()
        {
            return RedirectToAction("PostJob", "Job");
        }

        public IActionResult ManageJob()
        {
            return RedirectToAction("ManageJob", "Job");
        }

        public IActionResult ViewApplicants()
        {
            return RedirectToAction("Applications", "Application");
        }

        public IActionResult Profile()
        {
            return RedirectToAction("EditProfile", "Profile");
        }

    }
}

