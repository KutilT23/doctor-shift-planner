// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: ConfigLoader.cs, načtení konfigurace z JSON souboru

using System.Text.Json;
using System.Text.Json.Serialization;

namespace App.Models;

public static class ConfigLoader
{
    public static Config Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Config>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
            })
            ?? throw new InvalidDataException("Konfigurace je prázdná.");
    }
}