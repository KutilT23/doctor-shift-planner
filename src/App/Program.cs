// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Program.cs, vstupní bod aplikace, načte konfiguraci a spustí solver

using App;
using App.Models;
using App.Rules;

var configPath = Path.Combine(AppContext.BaseDirectory, "config.json");
var config = ConfigLoader.Load(configPath);
var rules = RuleFactory.Create(config);

string Names(List<int> ids) =>
    string.Join(",", ids.Select(id => config.Doctors.First(x => x.Id == id).Name));

// Zdroj zrušení: v režimu Timeout se token zruší sám po uplynutí času.
using var cts = new CancellationTokenSource();
if (config.Mode == SearchMode.Timeout)
    cts.CancelAfter(TimeSpan.FromSeconds(config.TimeoutSeconds));

var sw = System.Diagnostics.Stopwatch.StartNew();
var solver = new Solver(config, rules);

int found = 0;
object consoleLock = new(); // zámek, aby se víceřádkové výpisy z vláken nepromíchaly

int n = solver.SolveParallel(s =>
{
    // Atomické zvýšení, found++ by při více vláknech ztrácelo hodnoty.
    int current = Interlocked.Increment(ref found);

    // Vypíšeme jen první 3 rozpisy.
    if (current <= 3)
    {
        lock (consoleLock)
        {
            for (int d = 0; d < s.Days; d++)
                Console.WriteLine($"Den {d + 1}: denní={Names(s.Get(d, ShiftType.Day))}  noční={Names(s.Get(d, ShiftType.Night))}");
            Console.WriteLine();
        }
    }

    // Režim Limit: po dosažení N řešení zrušíme token, všechna vlákna skončí.
    if (config.Mode == SearchMode.Limit && current >= config.LimitN)
        cts.Cancel();
}, cts.Token);

Console.WriteLine($"Počet řešení: {n}");
Console.WriteLine($"Čas: {sw.Elapsed.TotalSeconds:F2} s");