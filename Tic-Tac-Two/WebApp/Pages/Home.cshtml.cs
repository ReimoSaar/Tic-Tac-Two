using Azure;
using DAL;
using DAL.configRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Shared;

namespace WebApp.Pages;

public class Home : AuthorizedPageModel {
    private readonly IConfigRepository _configRepository;

    public Home(AppDbContext context, IConfigRepository configRepository) {
        _configRepository = configRepository;
    }

    public SelectList ConfigSelectList { get; set; } = default!;
    [BindProperty(SupportsGet = true)]
    public MenuState MenuState { get; set; } = default!;
    
    public GameMode GameMode { get; set; } = default!;
    
    [BindProperty]
    public int ConfigId { get; set; }
    
    public override async Task<IActionResult> OnGetAuthorized() {
        var selectListData = _configRepository.GetConfigurationNames()
            .Select(name => new { id = name, value = name })
            .ToList();

        ConfigSelectList = new SelectList(selectListData, "id", "value");

        return Page();
    }

    public IActionResult OnPost() {
        return RedirectToPage(new { userName = UserName, menuState = MenuState });
    }
}