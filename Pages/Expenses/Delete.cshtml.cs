using FinanceWebApp.Data;
using FinanceWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class ExpenseDeleteModel : PageModel
{
    private readonly FinanceWebApp.Data.FinanceDbContext _db;
    public Expense? Expense { get; set; }
    [BindProperty] public int Id { get; set; }
    public ExpenseDeleteModel(FinanceWebApp.Data.FinanceDbContext db) { _db = db; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!int.TryParse(HttpContext.Session.GetString("UserId"), out var userId)) return RedirectToPage("/Account/Login");
        Expense = await _db.Expenses.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (Expense == null) return RedirectToPage("Index");
        Id = id; return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!int.TryParse(HttpContext.Session.GetString("UserId"), out var userId)) return RedirectToPage("/Account/Login");
        var exp = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == Id && e.UserId == userId);
        if (exp != null) { _db.Expenses.Remove(exp); await _db.SaveChangesAsync(); }
        return RedirectToPage("Index");
    }
}
