using GLMS.Web.Models;
using GLMS.Web.Repositories;
using Microsoft.AspNetCore.Mvc;

public class ClientController : Controller
{
    private readonly IClientRepository _repo;

    public ClientController(IClientRepository repo)
    {
        _repo = repo;
    }

    // GET: /Client/Create
    public IActionResult Create()
    {
        return View();
    }

    // CREATE
    [HttpPost]
    public IActionResult Create(Client client)
    {       
        _repo.Add(client);

        return RedirectToAction("Index");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var client = _repo.GetAll().FirstOrDefault(c => c.Id == id);

        if (client == null)
            return NotFound();

        _repo.Delete(client);

        return RedirectToAction("Index");
    }

    // GET: /Client
    public IActionResult Index()
    {
        var clients = _repo.GetAll();
        return View(clients);
    }
}