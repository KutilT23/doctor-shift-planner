using System.Text.Json;

namespace App.Models;

public static class ConfigLoader
{
    public static Config Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Config>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("Konfigurace je prázdná.");
    }
}