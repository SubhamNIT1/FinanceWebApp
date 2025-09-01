using FinanceWebApp.Data;
using FinanceWebApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class ExpensesIndexModel : PageModel
{
    private readonly FinanceWebApp.Data.FinanceDbContext _db;
    public List<Expense> Items { get; set; } = new();
    public decimal Total { get; set; }
    public string? Error { get; set; }
    public ExpensesIndexModel(FinanceWebApp.Data.FinanceDbContext db) { _db = db; }
    public async Task OnGet()
    {
        if (!int.TryParse(HttpContext.Session.GetString("UserId"), out var userId))
        {
            Error = "Please login first.";
            return;
        }
        Items = await _db.Expenses.Include(e => e.Category).Where(e => e.UserId == userId).OrderByDescending(e => e.Date).ToListAsync();
        Total = Items.Sum(e => e.Amount);
    }
}
