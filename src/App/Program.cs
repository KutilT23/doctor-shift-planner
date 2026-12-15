// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Program.cs, vstupní bod aplikace, načte konfiguraci a spustí solver

using App;
using App.Models;
using App.Rules;

var configPath = Path.Combine(AppContext.BaseDirectory, "config.json");
var config = ConfigLoader.Load(configPath);
var rules = new List<IRule> { new MaxOneShiftPerDayRule(), new NoDayAfterNightRule() };

var solver = new Solver(config, rules);
int n = solver.Solve(s =>
{
    for (int d = 0; d < s.Days; d++)
    {
        string day = string.Join(",", s.Get(d, ShiftType.Day).Select(id => config.Doctors.First(x => x.Id == id).Name));
        string night = string.Join(",", s.Get(d, ShiftType.Night).Select(id => config.Doctors.First(x => x.Id == id).Name));
        Console.WriteLine($"Den {d + 1}: denní={day}  noční={night}");
    }
    Console.WriteLine();
});
Console.WriteLine($"Počet řešení: {n}");