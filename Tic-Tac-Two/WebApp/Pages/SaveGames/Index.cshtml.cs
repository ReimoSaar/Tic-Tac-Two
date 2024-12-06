using DAL;
using DAL.gameRepository;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages.SaveGames {
    public class IndexModel : AuthenticatedPageModel {
        private readonly AppDbContext _context;
        private readonly IGameRepository _gameRepository;

        public IndexModel(AppDbContext context, IGameRepository gameRepository) {
            _context = context;
            _gameRepository = gameRepository;
        }

        public IList<SaveGame> SaveGames { get; set; } = default!;

        public override async Task<IActionResult> OnGetAuthenticated() {
            List<string> saveGameNames = _gameRepository.GetSaveGameNames();
            SaveGames = saveGameNames.Select(saveGameName => _gameRepository.GetSaveGameByName(saveGameName)).ToList();
            return Page();
        }
    }
}