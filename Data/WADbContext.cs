using Microsoft.EntityFrameworkCore;
using Work_Avenue.Models;

namespace Work_Avenue.Data
{
    public class WADbContext : DbContext
	{
		public WADbContext(DbContextOptions<WADbContext> options) : base(options) { }

		// Define your database tables
		public DbSet<Registration> Registration { get; set; }

        public DbSet<Application> Application { get; set; }

        public DbSet<Admin> Admin { get; set; }
    }
}
