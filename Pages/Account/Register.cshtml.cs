using System.Threading.Tasks;
using FinanceWebApp.Data;
using FinanceWebApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class RegisterModel : PageModel
{
    private readonly FinanceWebApp.Data.FinanceDbContext _db;
    [BindProperty] public string Username { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty] public string Email { get; set; } = "";
    public string? ErrorMessage { get; set; }
    public RegisterModel(FinanceWebApp.Data.FinanceDbContext db) { _db = db; }
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Username and password are required.";
            return Page();
        }
        if (await _db.Users.AnyAsync(u => u.Username == Username))
        {
            ErrorMessage = "Username already exists.";
            return Page();
        }
        var user = new User { Username = Username, Password = Password, Email = Email };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        HttpContext.Session.SetString("UserId", user.Id.ToString());
        HttpContext.Session.SetString("Username", user.Username);
        return RedirectToPage("/Expenses/Index");
    }
}
