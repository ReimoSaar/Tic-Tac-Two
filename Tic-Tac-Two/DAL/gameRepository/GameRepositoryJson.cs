using Domain;

namespace DAL.gameRepository;

public class GameRepositoryJson : IGameRepository {
    private static readonly string IdFilePath = $"{FileHelper.BasePath}id.txt";

    public GameRepositoryJson() {
        if (!File.Exists(IdFilePath)) {
            File.WriteAllText(IdFilePath, "1");
        }
    }

    public List<string> GetSaveGameNames() {
        return Directory
            .GetFiles(FileHelper.BasePath, "*" + FileHelper.GameExtension)
            .Select(fullFileName =>
                Path.GetFileNameWithoutExtension(
                    Path.GetFileNameWithoutExtension(fullFileName)
                )
            )
            .ToList()
            .OrderBy(name => name)
            .ToList();
    }
    
    public void SaveGame(SaveGame saveGame) {
        if (saveGame.Id == 0) {
            saveGame.Id = GetId();
        }
        else {
            Directory
                .GetFiles(FileHelper.BasePath, "*" + FileHelper.GameExtension)
                .Where(path => path.Contains($".{saveGame.Id}{FileHelper.GameExtension}"))
                .ToList()
                .ForEach(File.Delete);
        }
        var optionJsonStr = System.Text.Json.JsonSerializer.Serialize(saveGame);
        File.WriteAllText($"{FileHelper.BasePath}{saveGame.Name}.{saveGame.Id}{FileHelper.GameExtension}",
            optionJsonStr);
    }

    public SaveGame GetSaveGameByName(string saveGameName) {
        var saveGameJsonStr = File.ReadAllText($"{FileHelper.BasePath}{saveGameName}{FileHelper.GameExtension}");
        var saveGame = System.Text.Json.JsonSerializer.Deserialize<SaveGame>(saveGameJsonStr);
        return saveGame!;
    }

    public SaveGame GetSaveGameById(int id) {
        string filePath = Directory
            .GetFiles(FileHelper.BasePath, "*" + FileHelper.GameExtension)
            .First(path => path.Contains($".{id}{FileHelper.GameExtension}"));
        var saveGameJsonStr = File.ReadAllText(filePath);
        var saveGame = System.Text.Json.JsonSerializer.Deserialize<SaveGame>(saveGameJsonStr);
        return saveGame!;
    }

    private int GetId() {
        int id = Convert.ToInt32(File.ReadAllText(IdFilePath));
        File.WriteAllText(IdFilePath, (id + 1).ToString());
        return id;
    }
}