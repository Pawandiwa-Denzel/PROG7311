using GLMS.Web.Models;
using GLMS.Web.Repositories;
using GLMS.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ContractController : Controller
{
    private readonly IContractRepository _repo;
    private readonly AppDbContext _context;

    public ContractController(IContractRepository repo, AppDbContext context)
    {
        _repo = repo;
        _context = context;
    }

    // GET
    public IActionResult Create()
    {
        ViewBag.Clients = _repo.GetClients();
        return View();
    }


    // POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IFormCollection form, IFormFile signedAgreement)
    {
        System.IO.File.AppendAllText("debug.txt", "REAL POST HIT\n");

        var contract = new Contract
        {
            ClientId = int.Parse(form["ClientId"]),
            ServiceLevel = form["ServiceLevel"],
            Status = Enum.Parse<ContractStatus>(form["Status"]),
            StartDate = DateTime.Parse(form["StartDate"]),
            EndDate = DateTime.Parse(form["EndDate"]),
            ServiceRequests = new List<ServiceRequest>()
        };

        // FILE
        if (signedAgreement != null && signedAgreement.Length > 0)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(signedAgreement.FileName);
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/contracts");

            Directory.CreateDirectory(folder);

            var path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await signedAgreement.CopyToAsync(stream);
            }

            contract.FilePath = "/uploads/contracts/" + fileName;
        }

        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // INDEX 
    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
    {
        var query = _context.Contracts.Include(c => c.Client).AsQueryable();

        if (status != null)
            query = query.Where(c => c.Status == status);

        if (startDate != null)
            query = query.Where(c => c.StartDate >= startDate);

        if (endDate != null)
            query = query.Where(c => c.EndDate <= endDate);

        return View(await query.ToListAsync());
    }

    // DELETE
    public async Task<IActionResult> Delete(int id)
    {
        var contract = await _context.Contracts
            .Include(c => c.ServiceRequests)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract == null)
            return NotFound();

        _context.ServiceRequests.RemoveRange(contract.ServiceRequests);
        _context.Contracts.Remove(contract);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}