using Microsoft.EntityFrameworkCore;

namespace Mini_CRM.Data
{
	public class AppdbContext :DbContext
	{
		IConfiguration config;
		public AppdbContext(IConfiguration _config) 
		{
			config = _config;
		}

		public DbSet<Client> Clients { get; set; }
		public DbSet<AuditLog> AuditLogs { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer(config.GetConnectionString("ApplicationDbContext"));
			base.OnConfiguring(optionsBuilder);
		}
	}
}
