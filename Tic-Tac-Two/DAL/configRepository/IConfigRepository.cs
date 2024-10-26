using Domain;

namespace DAL.configRepository;

public interface IConfigRepository {
    List<string> GetConfigurationNames();
    GameConfiguration GetConfigurationByName(string configurationName);
    void SaveConfiguration(GameConfiguration config);
}