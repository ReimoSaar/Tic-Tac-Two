using DAL.configRepository;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Pages.GameConfigurations;

public class IndexModel(IConfigRepository configRepository) : AuthenticatedPageModel {
    public IList<GameConfiguration> GameConfigurations { get; set; } = default!;

    public override async Task<IActionResult> OnGetAuthenticated() {
        List<string> gameConfigNames = configRepository.GetConfigurationNames();
        GameConfigurations = gameConfigNames
            .Select(configName => configRepository.GetConfigurationByName(configName))
            .ToList();
        return Page();
    }
}