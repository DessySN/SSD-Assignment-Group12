
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSD_LAB1.Models;
using SSD_LAB1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Supervisor,Employee")]
public class CompanyContactsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CompanyContactsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: COMPANYCONTACTS
    public async Task<IActionResult> Index()
    {
        return View(await _context.CompanyContacts
            .Include(c => c.Company)
            .ToListAsync());
    }

    // GET: COMPANYCONTACTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var companycontact = await _context.CompanyContacts
            .Include(c => c.Company)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (companycontact == null)
        {
            return NotFound();
        }

        return View(companycontact);
    }

    // GET: COMPANYCONTACTS/Create
    [Authorize(Roles = "Supervisor")]
    public IActionResult Create()
    {
        PopulateCompanies();
        return View();
    }

    // POST: COMPANYCONTACTS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Supervisor")]
    public async Task<IActionResult> Create(
        [Bind("FirstName,LastName,JobTitle,Email,PhoneNumber,CompanyId")]
        CompanyContact companycontact)
    {
        if (ModelState.IsValid)
        {
            _context.Add(companycontact);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        PopulateCompanies(companycontact.CompanyId);
        return View(companycontact);
    }

    // GET: COMPANYCONTACTS/Edit/5
    [Authorize(Roles = "Supervisor")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var companycontact = await _context.CompanyContacts.FindAsync(id);

        if (companycontact == null)
        {
            return NotFound();
        }

        PopulateCompanies(companycontact.CompanyId);
        return View(companycontact);
    }

    // POST: COMPANYCONTACTS/Edit/5
    [Authorize(Roles = "Supervisor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("FirstName,LastName,JobTitle,Email,PhoneNumber,CompanyId")]
        CompanyContact submittedContact)
    {
        if (id == null)
        {
            return NotFound();
        }

        var companycontact = await _context.CompanyContacts.FindAsync(id);

        if (companycontact == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            companycontact.FirstName = submittedContact.FirstName;
            companycontact.LastName = submittedContact.LastName;
            companycontact.JobTitle = submittedContact.JobTitle;
            companycontact.Email = submittedContact.Email;
            companycontact.PhoneNumber = submittedContact.PhoneNumber;
            companycontact.CompanyId = submittedContact.CompanyId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        PopulateCompanies(submittedContact.CompanyId);
        return View(submittedContact);
    }

    // GET: COMPANYCONTACTS/Delete/5
    [Authorize(Roles = "Supervisor")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var companycontact = await _context.CompanyContacts
            .Include(c => c.Company)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (companycontact == null)
        {
            return NotFound();
        }

        return View(companycontact);
    }

    // POST: COMPANYCONTACTS/Delete/5
    [Authorize(Roles = "Supervisor")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var companycontact = await _context.CompanyContacts.FindAsync(id);

        if (companycontact != null)
        {
            _context.CompanyContacts.Remove(companycontact);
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
