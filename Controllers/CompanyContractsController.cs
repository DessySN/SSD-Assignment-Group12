
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using SSD_LAB1.Models;
using SSD_LAB1.Data;

[Authorize(Roles = "Supervisor,Employee")]
public class CompanyContractsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CompanyContractsController> _logger;

    public CompanyContractsController(
        ApplicationDbContext context,
        ILogger<CompanyContractsController> logger)
    {
        _context = context;
        _logger = logger;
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
            try
            {
                _context.Add(companycontract);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Company contract created successfully. Contract ID: {ContractId}. User: {User}",
                    companycontract.Id,
                    User.Identity?.Name);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error creating company contract. User: {User}",
                    User.Identity?.Name);

                throw;
            }
        }

        _logger.LogWarning(
            "Company contract creation failed because the submitted model was invalid. User: {User}",
            User.Identity?.Name);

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
            try
            {
                companycontract.ContractNumber = submittedContract.ContractNumber;
                companycontract.StartDate = submittedContract.StartDate;
                companycontract.EndDate = submittedContract.EndDate;
                companycontract.ContractValue = submittedContract.ContractValue;
                companycontract.Status = submittedContract.Status;
                companycontract.CompanyId = submittedContract.CompanyId;

                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Company contract updated successfully. Contract ID: {ContractId}. User: {User}",
                    companycontract.Id,
                    User.Identity?.Name);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating company contract ID: {ContractId}. User: {User}",
                    id,
                    User.Identity?.Name);

                throw;
            }
        }

        _logger.LogWarning(
            "Company contract update failed because the submitted model was invalid. Contract ID: {ContractId}. User: {User}",
            id,
            User.Identity?.Name);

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
            try
            {
                _context.CompanyContracts.Remove(companycontract);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Company contract deleted successfully. Contract ID: {ContractId}. User: {User}",
                    id,
                    User.Identity?.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error deleting company contract ID: {ContractId}. User: {User}",
                    id,
                    User.Identity?.Name);

                throw;
            }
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
