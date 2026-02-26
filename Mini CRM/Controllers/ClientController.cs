using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mini_CRM.Model;
using Mini_CRM.Service;

namespace Mini_CRM.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ClientController : ControllerBase
	{
		ClientService clientService;
		public ClientController(ClientService _clientService) 
		{
			clientService = _clientService;
		}

		[HttpPost]
		public void Add ([FromBody] ClientDTO clientDTO)
		{
			clientService.Add(clientDTO);
		}

		[HttpDelete]
		public void Delete (int Id)
		{
			clientService.Delete(Id);
		}

		[HttpGet]
		[Route("GetAllClients")]
		public IEnumerable<ClientDTO> Get()
		{
			return clientService.GetAll();
		}

	}
}
