using Domain;

namespace DAL.configRepository;

public class ConfigRepositoryJson : IConfigRepository{

    public ConfigRepositoryJson() {
        CheckAndCreateInitialConfig();
    }
    
    public List<string> GetConfigurationNames() {
        return Directory
            .GetFiles(FileHelper.BasePath, "*" + FileHelper.ConfigExtension)
            .Select(fullFileName =>
                Path.GetFileNameWithoutExtension(
                    Path.GetFileNameWithoutExtension(fullFileName)
                )
            )
            .ToList();
    }

    public GameConfiguration GetConfigurationByName(string name) {
        var configJsonStr = System.IO.File.ReadAllText(FileHelper.BasePath + name + FileHelper.ConfigExtension);
        var config = System.Text.Json.JsonSerializer.Deserialize<GameConfiguration>(configJsonStr);
        return config!;
    }

    public void SaveConfiguration(GameConfiguration config) {
        var optionJsonStr = System.Text.Json.JsonSerializer.Serialize(config);
        System.IO.File.WriteAllText(FileHelper.BasePath + config.Name + FileHelper.ConfigExtension,
            optionJsonStr);
    }

    private void CheckAndCreateInitialConfig() {
        var data = System.IO.Directory.GetFiles(FileHelper.BasePath, "*" + FileHelper.ConfigExtension).ToList();
        if (data.Count != 0) return;
        var hardcodedRepo = new ConfigRepositoryHardcoded();
        var optionNames = hardcodedRepo.GetConfigurationNames();
        foreach (var optionName in optionNames) {
            var gameOption = hardcodedRepo.GetConfigurationByName(optionName);
            SaveConfiguration(gameOption);
        }
    }
}