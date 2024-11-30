using DAL;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages.GameConfigurations;

public class IndexModel : AuthorizedPageModel {
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context) {
        _context = context;
    }

    public IList<GameConfiguration> GameConfiguration { get; set; } = default!;

    public override async Task<IActionResult> OnGetAuthorized() {
        GameConfiguration = await _context.GameConfigurations.ToListAsync();
        return Page();
    }
}