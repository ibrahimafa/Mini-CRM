using System.ComponentModel.DataAnnotations;

namespace Mini_CRM.Data
{
	public class AuditLog
	{
		public int Id { get; set; }

		[Required]
		public string Action { get; set; }  

		[Required]
		public int ClientId { get; set; }

		public DateTime Timestamp { get; set; } = DateTime.UtcNow;

		public string? Details { get; set; }
	}
}
