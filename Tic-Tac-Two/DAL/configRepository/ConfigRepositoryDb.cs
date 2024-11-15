using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.configRepository;

public class ConfigRepositoryDb() : IConfigRepository {

    private readonly AppDbContext _appDbContext = null!;

    public ConfigRepositoryDb(AppDbContext appDbContext) : this() {
        _appDbContext = appDbContext;
        CheckAndCreateInitialConfig();
    }
    
    public List<string> GetConfigurationNames() {
        return _appDbContext.GameConfigurations
            .Select(gameConfig => gameConfig.Name)
            .ToList();
    }

    public GameConfiguration GetConfigurationByName(string configurationName) {
        return _appDbContext.GameConfigurations
            .First(gameConfig => gameConfig.Name == configurationName);
    }

    public void SaveConfiguration(GameConfiguration config) {
        _appDbContext.GameConfigurations.Add(config);
        _appDbContext.SaveChanges();
    }
    
    private void CheckAndCreateInitialConfig() {
        var data = GetConfigurationNames();
        if (data.Count != 0) return;
        var hardcodedRepo = new ConfigRepositoryHardcoded();
        var optionNames = hardcodedRepo.GetConfigurationNames();
        foreach (var optionName in optionNames) {
            var gameOption = hardcodedRepo.GetConfigurationByName(optionName);
            SaveConfiguration(gameOption);
        }
    }
}