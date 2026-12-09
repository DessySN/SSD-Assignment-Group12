
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using SSD_LAB1.Models;
using SSD_LAB1.Data;

[Authorize(Roles = "Supervisor,Employee")]
public class CompaniesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CompaniesController> _logger;

    public CompaniesController(
        ApplicationDbContext context,
        ILogger<CompaniesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: Companies
    public async Task<IActionResult> Index()
    {
        return View(await _context.Companies.ToListAsync());
    }

    // GET: Companies/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var company = await _context.Companies
            .FirstOrDefaultAsync(m => m.Id == id);

        if (company == null)
        {
            return NotFound();
        }

        return View(company);
    }

    // GET: Companies/Create
    [Authorize(Roles = "Supervisor")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Companies/Create
    [Authorize(Roles = "Supervisor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name,YearsInBusiness,Website,Province")] Company company)
    {
        if (ModelState.IsValid)
        {
            try
            {
                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Company created successfully. Company ID: {CompanyId}. User: {User}",
                    company.Id,
                    User.Identity?.Name);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error creating a company. User: {User}",
                    User.Identity?.Name);

                throw;
            }
        }

        _logger.LogWarning(
            "Company creation failed because the submitted model was invalid. User: {User}",
            User.Identity?.Name);

        return View(company);
    }

    // GET: Companies/Edit/5
    [Authorize(Roles = "Supervisor")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var company = await _context.Companies.FindAsync(id);

        if (company == null)
        {
            return NotFound();
        }

        return View(company);
    }

    // POST: Companies/Edit/5
    [Authorize(Roles = "Supervisor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Name,YearsInBusiness,Website,Province")] Company submittedCompany)
    {
        if (id == null)
        {
            return NotFound();
        }

        var company = await _context.Companies.FindAsync(id);

        if (company == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                company.Name = submittedCompany.Name;
                company.YearsInBusiness = submittedCompany.YearsInBusiness;
                company.Website = submittedCompany.Website;
                company.Province = submittedCompany.Province;

                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Company updated successfully. Company ID: {CompanyId}. User: {User}",
                    company.Id,
                    User.Identity?.Name);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating company ID: {CompanyId}. User: {User}",
                    id,
                    User.Identity?.Name);

                throw;
            }
        }

        _logger.LogWarning(
            "Company update failed because the submitted model was invalid. Company ID: {CompanyId}. User: {User}",
            id,
            User.Identity?.Name);

        return View(submittedCompany);
    }

    // GET: Companies/Delete/5
    [Authorize(Roles = "Supervisor")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var company = await _context.Companies
            .FirstOrDefaultAsync(m => m.Id == id);

        if (company == null)
        {
            return NotFound();
        }

        return View(company);
    }

    // POST: Companies/Delete/5
    [Authorize(Roles = "Supervisor")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var company = await _context.Companies.FindAsync(id);

        if (company == null)
        {
            return NotFound();
        }

        try
        {
            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Company deleted successfully. Company ID: {CompanyId}. User: {User}",
                id,
                User.Identity?.Name);

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error deleting company ID: {CompanyId}. User: {User}",
                id,
                User.Identity?.Name);

            throw;
        }
    }
}
