using System.Threading.Tasks;
using FinanceWebApp.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class LoginModel : PageModel
{
    private readonly FinanceWebApp.Data.FinanceDbContext _db;
    [BindProperty] public string Username { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    public string? ErrorMessage { get; set; }
    public LoginModel(FinanceWebApp.Data.FinanceDbContext db) { _db = db; }
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == Username && u.Password == Password);
        if (user == null)
        {
            ErrorMessage = "Invalid credentials.";
            return Page();
        }
        HttpContext.Session.SetString("UserId", user.Id.ToString());
        HttpContext.Session.SetString("Username", user.Username);
        return RedirectToPage("/Expenses/Index");
    }
}
