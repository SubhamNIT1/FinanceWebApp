using System.Linq;
using System.Threading.Tasks;
using FinanceWebApp.Data;
using FinanceWebApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class ReportsModel : PageModel
{
    private readonly FinanceDbContext _db;

    public ReportsModel(FinanceDbContext db) { _db = db; }

    public List<Expense> Expenses { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public async Task OnGet(DateTime? fromDate, DateTime? toDate)
    {
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdStr)) return;

        int userId = int.Parse(userIdStr);
        FromDate = fromDate;
        ToDate = toDate;

        var query = _db.Expenses
            .Include(e => e.Category)
            .Where(e => e.UserId == userId);

        if (FromDate.HasValue)
            query = query.Where(e => e.Date >= FromDate.Value);

        if (ToDate.HasValue)
            query = query.Where(e => e.Date <= ToDate.Value);

        Expenses = await query.OrderByDescending(e => e.Date).ToListAsync();
        TotalAmount = Expenses.Sum(e => e.Amount);
    }
}
