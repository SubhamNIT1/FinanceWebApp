using FinanceWebApp.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class IndexModel : PageModel
{
    private readonly FinanceDbContext _db;
    public bool IsLoggedIn { get; set; }
    public decimal TotalAmount { get; set; }

    public IndexModel(FinanceDbContext db) { _db = db; }

    public async Task OnGet()
    {
        try
        {
            IsLoggedIn = !string.IsNullOrEmpty(HttpContext.Session.GetString("Username"));

            var userIdStr = HttpContext.Session.GetString("UserId");

            if (IsLoggedIn && int.TryParse(userIdStr, out var userId))
            {
                TotalAmount = await _db.Expenses
                    .Where(e => e.UserId == userId)
                    .SumAsync(e => (decimal?)e.Amount) ?? 0m;
            }
        }
        catch
        {
            // prevent crash, just fallback
            IsLoggedIn = false;
            TotalAmount = 0;
        }
    }
}
