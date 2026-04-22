using GLMS.Web.Models;

public interface IClientRepository
{
    List<Client> GetAll();
    void Add(Client client);
    void Delete(Client client);
}