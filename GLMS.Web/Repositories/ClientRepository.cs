using GLMS.Web.Data;
using GLMS.Web.Models;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Client> GetAll()
    {
        return _context.Clients.ToList();
    }

    public void Add(Client client)
    {
        _context.Clients.Add(client);
        _context.SaveChanges();
    }
    public void Delete(Client client)
    {
        _context.Clients.Remove(client);
        _context.SaveChanges();
    }
}