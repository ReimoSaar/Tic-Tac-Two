using DAL;
using DAL.configRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages;

public class Home(IConfigRepository configRepository) : AuthenticatedPageModel {
    public SelectList ConfigSelectList { get; set; } = default!;
    
    [BindProperty]
    public int ConfigId { get; set; }
    
    public override async Task<IActionResult> OnGetAuthenticated() {
        var selectListData = configRepository.GetConfigurationNames()
            .Select(name => new { id = name, value = name })
            .ToList();

        ConfigSelectList = new SelectList(selectListData, "id", "value");

        return Page();
    }
}