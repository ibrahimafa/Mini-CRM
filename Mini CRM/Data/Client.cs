using System.ComponentModel.DataAnnotations;

namespace Mini_CRM.Data
{
	public class Client
	{

		public int Id { get; set; }

		[Required]
		public string FullName { get; set; }

		[Required]
		[EmailAddress]
		[StringLength(100)]
		public string Email { get; set; }

		[Required]
		[Phone]
		public string PhoneNumber { get; set; }

		public DateTime CreateDate { get; set; }
			
	}
}
