using System;
using ElevateWorkForceSolutions.Models;
using Microsoft.EntityFrameworkCore;
namespace ElevateWorkForceSolutions.Data

{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
		{

		}
		public DbSet<Register> AllRegistrations { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
    }
}

