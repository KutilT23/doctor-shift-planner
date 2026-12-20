// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Program.cs, vstupní bod aplikace, textové menu

using App;
using App.Models;
using App.Rules;

// Cesta ke konfiguraci: jako argument (App.exe moje.json), jinak config.json vedle programu.
var configPath = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "config.json");
var config = ConfigLoader.Load(configPath);
var rules = RuleFactory.Create(config);
var controller = new Controller(config, rules);
var logName = $"log_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
Logger.Init(Path.Combine(AppContext.BaseDirectory, logName));
Logger.Log($"Konfigurace: {configPath}, dní={config.Days}, lékařů={config.Doctors.Count}, vláken={config.Threads}, režim={config.Mode}");

Console.WriteLine($"Konfigurace: {configPath}");
Console.WriteLine($"Dní: {config.Days}, lékařů: {config.Doctors.Count}, vláken: {config.Threads}, režim: {config.Mode}");
Console.WriteLine("Příkazy: start, status, show, why, pause, resume, restart, quit");

while (true)
{
    Console.Write("> ");
    var cmd = Console.ReadLine()?.Trim().ToLowerInvariant();
    if (cmd == null) break; // konec vstupu
    if (cmd != "") Logger.Log($"Příkaz: {cmd}");

    var parts = cmd.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var name = parts.Length > 0 ? parts[0] : "";

    switch (name)
    {
        case "start":   controller.Start(); break;
        case "status":  controller.Status(); break;
        case "show":
            int count = parts.Length > 1 && int.TryParse(parts[1], out var c) ? c : 3;
            controller.Show(count);
            break;
        case "why":     controller.Why(); break;    
        case "pause":   controller.Pause(); break;
        case "resume":  controller.Resume(); break;
        case "restart": controller.Restart(); break;
        case "quit":
            controller.Stop();
            Logger.Close();
            return;
        case "":        break;
        default: Console.WriteLine("Neznámý příkaz."); break;
    }
}
controller.Stop();
Logger.Close();