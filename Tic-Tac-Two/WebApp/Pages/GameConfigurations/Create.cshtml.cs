using DAL;
using DAL.configRepository;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages.GameConfigurations;

public class CreateModel : AuthenticatedPageModel {
    private readonly IConfigRepository _configRepository;

    public CreateModel(IConfigRepository configRepository) {
        _configRepository = configRepository;
    }

    [BindProperty]
    public GameConfiguration GameConfiguration { get; set; } = default!;

    public override async Task<IActionResult> OnGetAuthenticated() {
        return Page();
    }

    // For more information, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        _configRepository.SaveConfiguration(GameConfiguration);

        return RedirectToPage("./Index", new { userName = UserName });
    }
}