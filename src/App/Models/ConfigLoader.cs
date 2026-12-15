// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: ConfigLoader.cs, načtení konfigurace z JSON souboru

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