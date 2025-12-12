// Create this in a Services folder (e.g., Services/JobService.cs)
using System.Collections.Generic;
using ElevateWorkForceSolutions.Data;
using ElevateWorkForceSolutions.Models;

namespace ElevateWorkForceSolutions.Services
{
    public interface IJobService
    {
        IEnumerable<Job> GetAllJobsForUser(string userId, string name);
        Job GetJobById(int id);
        void DeleteJob(int id);
        void AddJob(Job job);
    }

    public class JobService : IJobService
    {
        // This is a placeholder implementation - replace with actual data access
        private readonly List<Job> _jobs = new List<Job>();
        private readonly ApplicationDbContext _context;

        public JobService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Your existing methods

        // Implement the AddJob method
        public void AddJob(Job job)
        {
            try
            {
                _context.Jobs.Add(job);
                var saveResult = _context.SaveChanges();
                Console.WriteLine($"SaveChanges result: {saveResult} records affected");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in JobService.AddJob: {ex.Message}");
                // Re-throw to let the controller handle it
                throw;
            }
        }
        public JobService()
        {
            // Add some sample data
            _jobs.Add(new Job { Id = 1, Title = "Software Developer",Company="Apple",Location="Nepal", Salary=150000, Description = "C# Developer", PostedDate=DateTime.Now });
            _jobs.Add(new Job { Id = 2, Title = "Web Designer", Company = "Windows", Location = "India", Salary = 150000, Description = "UI/UX Designer", PostedDate = DateTime.Now });
        }

        public IEnumerable<Job> GetAllJobsForUser(string userId, string name)
        {
            // Implement filtering by userId and name
            return _jobs;
        }


        public Job GetJobById(int id)
        {
            return _jobs.Find(j => j.Id == id);
        }

        public void DeleteJob(int id)
        {
            var job = GetJobById(id);
            if (job != null)
            {
                _jobs.Remove(job);
            }
        }
    }
}