using FinanceWebApp.Data;
using FinanceWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class ExpenseCreateModel : PageModel
{
    private readonly FinanceWebApp.Data.FinanceDbContext _db;
    [BindProperty] public Expense Expense { get; set; } = new Expense { Date = DateTime.Today };
    public List<SelectListItem> CategoryOptions { get; set; } = new();
    public ExpenseCreateModel(FinanceWebApp.Data.FinanceDbContext db) { _db = db; }
    public async Task<IActionResult> OnGet()
    {
        if (!int.TryParse(HttpContext.Session.GetString("UserId"), out var userId)) return RedirectToPage("/Account/Login");
        await PopulateCategories(); return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!int.TryParse(HttpContext.Session.GetString("UserId"), out var userId)) return RedirectToPage("/Account/Login");
        if (!ModelState.IsValid) { await PopulateCategories(); return Page(); }
        Expense.UserId = userId; _db.Expenses.Add(Expense); await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
    private async Task PopulateCategories()
    {
        CategoryOptions = await _db.Categories.OrderBy(c => c.Name)
          .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToListAsync();
    }
}
