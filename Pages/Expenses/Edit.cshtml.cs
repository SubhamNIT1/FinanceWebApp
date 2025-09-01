using FinanceWebApp.Data;
using FinanceWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class ExpenseEditModel : PageModel
{
    private readonly FinanceWebApp.Data.FinanceDbContext _db;
    [BindProperty] public Expense Expense { get; set; } = new();
    public List<SelectListItem> CategoryOptions { get; set; } = new();
    public ExpenseEditModel(FinanceWebApp.Data.FinanceDbContext db) { _db = db; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!int.TryParse(HttpContext.Session.GetString("UserId"), out var userId)) return RedirectToPage("/Account/Login");
        Expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId) ?? new Expense();
        if (Expense.Id == 0) return RedirectToPage("Index");
        await PopulateCategories(); return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!int.TryParse(HttpContext.Session.GetString("UserId"), out var userId)) return RedirectToPage("/Account/Login");
        var existing = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == Expense.Id && e.UserId == userId);
        if (existing == null) return RedirectToPage("Index");
        existing.Date = Expense.Date; existing.Amount = Expense.Amount; existing.Description = Expense.Description; existing.CategoryId = Expense.CategoryId;
        await _db.SaveChangesAsync(); return RedirectToPage("Index");
    }
    private async Task PopulateCategories()
    {
        CategoryOptions = await _db.Categories.OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToListAsync();
    }
}
