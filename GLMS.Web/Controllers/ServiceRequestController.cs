using GLMS.Web.Data;
using GLMS.Web.Models;
using GLMS.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ServiceRequestController : Controller
{
    private readonly AppDbContext _context;
    private readonly CurrencyService _currencyService;

    public ServiceRequestController(AppDbContext context, CurrencyService currencyService)
    {
        _context = context;
        _currencyService = currencyService;
    }

    // LIST
    public async Task<IActionResult> Index()
    {
        var requests = await _context.ServiceRequests
            .Include(s => s.Contract)
            .ToListAsync();

        return View(requests);
    }

    // CREATE (GET)
    public IActionResult Create()
    {
        ViewBag.Contracts = _context.Contracts.ToList();
        return View();
    }

    // CREATE (POST)
    [HttpPost]
    public async Task<IActionResult> Create(ServiceRequest request)
    {
        var contract = await _context.Contracts
            .FirstOrDefaultAsync(c => c.Id == request.ContractId);

        if (contract == null)
        {
            ModelState.AddModelError("", "Invalid contract selected.");
            ViewBag.Contracts = _context.Contracts.ToList();
            return View(request);
        }

        // STATUS RULE CHECK
        if (contract.Status == ContractStatus.Expired ||
            contract.Status == ContractStatus.OnHold)
        {
            ModelState.AddModelError("", "Cannot create Service Request. Contract is not active.");
            ViewBag.Contracts = _context.Contracts.ToList();
            return View(request);
        }

        // currency logic
        var rate = await _currencyService.GetUsdToZarRate();
        request.CostZAR = request.CostUSD * rate;

        _context.ServiceRequests.Add(request);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // DELETE
    public async Task<IActionResult> Delete(int id)
    {
        var request = await _context.ServiceRequests.FindAsync(id);

        if (request == null)
            return NotFound();

        _context.ServiceRequests.Remove(request);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}