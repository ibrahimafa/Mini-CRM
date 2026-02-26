using Mini_CRM.Model;

namespace Mini_CRM.Service
{
	public interface IClientService
	{
		void Add(ClientDTO clientDTO);
		void Delete(int Id);
		IEnumerable<ClientDTO> GetAll();

	}
}
