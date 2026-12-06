
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSD_LAB1.Models;
using SSD_LAB1.Data;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Supervisor,Employee")]
public class CompaniesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CompaniesController(ApplicationDbContext context)
    {
        _context = context;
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
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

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
            company.Name = submittedCompany.Name;
            company.YearsInBusiness = submittedCompany.YearsInBusiness;
            company.Website = submittedCompany.Website;
            company.Province = submittedCompany.Province;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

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

        _context.Companies.Remove(company);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
