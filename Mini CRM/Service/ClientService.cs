using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Mini_CRM.Data;
using Mini_CRM.Model;

namespace Mini_CRM.Service
{
	public class ClientService
	{
		AppdbContext context;
		IMapper mapper;
		public ClientService(AppdbContext _context , IMapper _mapper) 
		{
			context = _context;
			mapper = _mapper;
		}

		public void Add (ClientDTO clientDTO)
		{
			var client = mapper.Map<Client>(clientDTO);
			if (client.Id == default)
			{
				context.Clients.Add(client);
			}
			else
			{
				context.Clients.Update(client);
			}
			context.SaveChanges();

			AddAudit(client.Id == default ? "Create" : "Update", client.Id,
				$"Client {client.FullName} saved");
		}

		public void Delete (int Id)
		{
			var client = context.Clients.Find(Id);
			if (client != null)
			{
				context.Clients.Remove(client);
				context.SaveChanges();
				AddAudit("Delete", Id, $"Client deleted: {client.FullName}");
			}
			else
			{
				throw new KeyNotFoundException($"Categorie with this Id {Id} not Found");
			}
		}


		public IEnumerable<ClientDTO> GetAll()
		{
			List<Client> allclients = context.Clients.AsNoTracking().ToList();
			List<ClientDTO> clientDTOs = allclients.Select(c => new ClientDTO
			{
				Id = c.Id,
				Email = c.Email,
				FullName = c.FullName,
				PhoneNumber = c.PhoneNumber,
			}).ToList();
			return clientDTOs;
		}



		private void AddAudit(string action, int clientId, string? details = null)
		{
			context.AuditLogs.Add(new AuditLog
			{
				Action = action,
				ClientId = clientId,
				Timestamp = DateTime.UtcNow,
				Details = details
			});

			context.SaveChanges();
		}

	}
}
