
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSD_LAB1.Models;
using SSD_LAB1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Supervisor,Employee")]
public class CompanyContractsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CompanyContractsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: COMPANYCONTRACTS
    public async Task<IActionResult> Index()
    {
        return View(await _context.CompanyContracts
            .Include(c => c.Company)
            .ToListAsync());
    }

    // GET: COMPANYCONTRACTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var companycontract = await _context.CompanyContracts
            .Include(c => c.Company)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (companycontract == null)
        {
            return NotFound();
        }

        return View(companycontract);
    }

    // GET: COMPANYCONTRACTS/Create
    [Authorize(Roles = "Supervisor")]
    public IActionResult Create()
    {
        PopulateCompanies();
        return View();
    }

    // POST: COMPANYCONTRACTS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Supervisor")]
    public async Task<IActionResult> Create(
        [Bind("ContractNumber,StartDate,EndDate,ContractValue,Status,CompanyId")]
        CompanyContract companycontract)
    {
        if (ModelState.IsValid)
        {
            _context.Add(companycontract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        PopulateCompanies(companycontract.CompanyId);
        return View(companycontract);
    }

    // GET: COMPANYCONTRACTS/Edit/5
    [Authorize(Roles = "Supervisor")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var companycontract = await _context.CompanyContracts.FindAsync(id);

        if (companycontract == null)
        {
            return NotFound();
        }

        PopulateCompanies(companycontract.CompanyId);
        return View(companycontract);
    }

    // POST: COMPANYCONTRACTS/Edit/5
    [Authorize(Roles = "Supervisor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("ContractNumber,StartDate,EndDate,ContractValue,Status,CompanyId")]
        CompanyContract submittedContract)
    {
        if (id == null)
        {
            return NotFound();
        }

        var companycontract = await _context.CompanyContracts.FindAsync(id);

        if (companycontract == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            companycontract.ContractNumber = submittedContract.ContractNumber;
            companycontract.StartDate = submittedContract.StartDate;
            companycontract.EndDate = submittedContract.EndDate;
            companycontract.ContractValue = submittedContract.ContractValue;
            companycontract.Status = submittedContract.Status;
            companycontract.CompanyId = submittedContract.CompanyId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        PopulateCompanies(submittedContract.CompanyId);
        return View(submittedContract);
    }

    // GET: COMPANYCONTRACTS/Delete/5
    [Authorize(Roles = "Supervisor")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var companycontract = await _context.CompanyContracts
            .FirstOrDefaultAsync(m => m.Id == id);

        if (companycontract == null)
        {
            return NotFound();
        }

        return View(companycontract);
    }

    // POST: COMPANYCONTRACTS/Delete/5
    [Authorize(Roles = "Supervisor")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var companycontract = await _context.CompanyContracts.FindAsync(id);

        if (companycontract != null)
        {
            _context.CompanyContracts.Remove(companycontract);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private void PopulateCompanies(int? selectedCompanyId = null)
    {
        ViewData["CompanyId"] = new SelectList(
            _context.Companies.OrderBy(c => c.Name).ToList(),
            "Id",
            "Name",
            selectedCompanyId);
    }
}
