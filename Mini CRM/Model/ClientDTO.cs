using AutoMapper;
using Mini_CRM.Data;
using System.ComponentModel.DataAnnotations;

namespace Mini_CRM.Model
{
	[AutoMap(typeof(Client),ReverseMap =true)]
	public class ClientDTO
	{
		public int Id { get; set; }
		public string FullName { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
	}
}
