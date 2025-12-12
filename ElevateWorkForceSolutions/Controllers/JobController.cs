using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ElevateWorkForceSolutions.Models;
using ElevateWorkForceSolutions.Data;
using ElevateWorkForceSolutions.Services;

namespace ElevateWorkForceSolutions.Controllers
{
    public class JobController : Controller

    {
        private readonly IJobService _jobService;

        // Add constructor for dependency injection
        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        public IActionResult PostJob()
        {
            return View();
        }

        [HttpPost]
        public IActionResult PostJob(Job job)
        {
            // Debug information
            System.Diagnostics.Debug.WriteLine("PostJob method called");
            System.Diagnostics.Debug.WriteLine($"Job Title: {job?.Title ?? "null"}");
            System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

            // Log all model state errors
            foreach (var key in ModelState.Keys)
            {
                var state = ModelState[key];
                if (state.Errors.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"Errors for {key}:");
                    foreach (var error in state.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($" - {error.ErrorMessage}");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Set the job owner to the current user
                    job.UserName = User.Identity?.Name ?? "anonymous";

                    // Add the job to the database
                    _jobService.AddJob(job);

                    // Redirect to the job listing page after successful submission
                    return RedirectToAction("ManageJob");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                    ModelState.AddModelError("", "Error saving to database: " + ex.Message);
                }
            }

            // If ModelState is not valid, return the view with the job model to show validation errors
            return View(job);
        }


        // GET: /<controller>/


        // GET: Job/ManageJob
        public ActionResult ManageJob()
        {
            var jobs = _jobService.GetAllJobsForUser(User.Identity.Name, ""); // Assuming you have a service that fetches jobs
            return View(new ManageJobViewModel { Jobs = jobs });
        }

        // Example for Edit and Delete actions
        public ActionResult EditJob(int id)
        {
            var job = _jobService.GetJobById(id); // Fetch job by ID
            return View(job); // Show edit form
        }

        public ActionResult DeleteJob(int id)
        {
            _jobService.DeleteJob(id); // Delete job by ID
            return RedirectToAction("ManageJob"); // After deleting, redirect to manage job view
        }

        public IActionResult Joblists()
        {
            try
            {
                // Make sure we're returning a non-null model
                var jobs = _jobService?.GetAllJobsForUser(User.Identity?.Name ?? "", "") ?? new List<Job>();
                return View(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error in Joblists action: {ex.Message}");

                // Return an empty list to avoid null reference
                return View(new List<Job>());
            }
        }
    }
}