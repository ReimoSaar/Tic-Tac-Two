using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.configRepository;

public class ConfigRepositoryDb : IConfigRepository {
    
    private static readonly AppDbContext DbContext = new();

    public ConfigRepositoryDb() {
        CheckAndCreateInitialConfig();
    }
    
    public List<string> GetConfigurationNames() {
        return DbContext.GameConfigurations
            .Select(gameConfig => gameConfig.Name)
            .ToList();
    }

    public GameConfiguration GetConfigurationByName(string configurationName) {
        return DbContext.GameConfigurations
            .First(gameConfig => gameConfig.Name == configurationName);
    }

    public void SaveConfiguration(GameConfiguration config) {
        DbContext.GameConfigurations.Add(config);
        DbContext.SaveChanges();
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