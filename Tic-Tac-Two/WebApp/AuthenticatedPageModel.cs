using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp;

public abstract class AuthenticatedPageModel : PageModel {
    
    [BindProperty(SupportsGet = true)]
    public string UserName { get; set; } = default!;
    
    public abstract Task<IActionResult> OnGetAuthenticated();

    public async Task<IActionResult> OnGetAsync() {
        if (string.IsNullOrEmpty(UserName)) {
            return RedirectToPage("/Index", new { error = "No username provided." });
        }
        ViewData[Constants.Username] = UserName;
        return await OnGetAuthenticated();
    }
}