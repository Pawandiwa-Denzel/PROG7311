using GLMS.Web.Models;

public interface IContractRepository
{
    Task<List<Contract>> GetAllAsync();
    Task<Contract> GetByIdAsync(int id);
    Task AddAsync(Contract contract);

    List<Client> GetClients();
}