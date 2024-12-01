using DAL.configRepository;
using DAL.gameRepository;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages.SaveGames {
    public class CreateModel : AuthenticatedPageModel {
        private readonly IGameRepository _gameRepository;
        private readonly IConfigRepository _configRepository;

        public CreateModel(IGameRepository gameGameRepository, IConfigRepository configRepository) {
            _gameRepository = gameGameRepository;
            _configRepository = configRepository;
        }

        public override async Task<IActionResult> OnGetAuthenticated() {
            List<string> configNames = _configRepository.GetConfigurationNames();
            List<GameConfiguration> gameConfigs = configNames
                .Select(configName => _configRepository.GetConfigurationByName(configName))
                .ToList();
            ViewData["GameConfigurationName"] = new SelectList(gameConfigs, "Name", "Name");
            return Page();
        }

        [BindProperty]
        public SaveGame SaveGame { get; set; } = default!;

        [BindProperty]
        public string GameConfigurationName { get; set; } = default!;

        public Task<IActionResult> OnPostAsync() {
            if (!ModelState.IsValid) {
                return Task.FromResult<IActionResult>(Page());
            }

            GameConfiguration config = _configRepository.GetConfigurationByName(GameConfigurationName);
            SaveGame.GameConfiguration = config;

            _gameRepository.SaveGame(SaveGame);

            return Task.FromResult<IActionResult>(RedirectToPage("/TicTacTwo/JoinGame", new { userName = UserName, saveGameId = SaveGame.Id }));
        }
    }
}