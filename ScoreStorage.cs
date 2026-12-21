using System.Text.Encodings.Web;
using System.Text.Json;
namespace game1;

public class ScoreStorage
{
    private const string FilePath = "scores.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public Dictionary<string, PlayerStats> Load()
    {
        if (!File.Exists(FilePath))
        {
            //товарищ читает заглавные буквы и маленькие одинако и не различат их
            return new Dictionary<string, PlayerStats>(StringComparer.OrdinalIgnoreCase);
        }

        string json = File.ReadAllText(FilePath); //читате все
        var stats = JsonSerializer.Deserialize<Dictionary<string, PlayerStats>>(json); //жсон в сишарп
        return stats == null
            ? new Dictionary<string, PlayerStats>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, PlayerStats>(stats, StringComparer.OrdinalIgnoreCase);
    }

    public void Save(Dictionary<string, PlayerStats> stats)
    {
        string json = JsonSerializer.Serialize(stats, JsonOptions); //сишарп в жсон
        File.WriteAllText(FilePath, json);
    }
}