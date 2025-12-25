using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class UserData
{
    public List<string> FavoritePaths { get; set; } = new List<string>();
    public Dictionary<string, List<string>> Playlists { get; set; } = new Dictionary<string, List<string>>();

    

public static class FileService
{
    private static string FavPath = "favorites.json";
    private static string PlaylistPath = "playlists.json";

    // --- FAVORITES ---
    public static List<string> LoadFavorites()
    {
        if (!File.Exists(FavPath)) return new List<string>();
        return JsonSerializer.Deserialize<List<string>>(File.ReadAllText(FavPath)) ?? new List<string>();
    }

    public static void SaveFavorites(List<string> favs)
    {
        File.WriteAllText(FavPath, JsonSerializer.Serialize(favs));
    }

    // --- PLAYLISTS ---
    public static Dictionary<string, List<string>> LoadPlaylists()
    {
        if (!File.Exists(PlaylistPath)) return new Dictionary<string, List<string>>();
        return JsonSerializer.Deserialize<Dictionary<string, List<string>>>(File.ReadAllText(PlaylistPath))
               ?? new Dictionary<string, List<string>>();
    }

    public static void SavePlaylists(Dictionary<string, List<string>> lists)
    {
        File.WriteAllText(PlaylistPath, JsonSerializer.Serialize(lists, new JsonSerializerOptions { WriteIndented = true }));
    }
}
}