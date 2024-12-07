using DAL;
using DAL.configRepository;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages.GameConfigurations {
    public class EditModel : AuthenticatedPageModel {
        private readonly IConfigRepository _configRepository;

        public EditModel(IConfigRepository configRepository) {
            _configRepository = configRepository;
        }

        [BindProperty]
        public GameConfiguration GameConfiguration { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? Name { get; set; } = default!;

        public override async Task<IActionResult> OnGetAuthenticated() {
            if (Name == null) {
                return NotFound();
            }

            var gameConfiguration = _configRepository.GetConfigurationByName(Name);

            GameConfiguration = gameConfiguration;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync() {
            if (!ModelState.IsValid) {
                return Page();
            }

            _configRepository.SaveConfiguration(GameConfiguration);

            return RedirectToPage("./Index", new { userName = UserName });
        }
    }
}