// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Program.cs, vstupní bod aplikace

using System.Collections.Concurrent;
using App;
using App.Models;
using App.Rules;

var configPath = Path.Combine(AppContext.BaseDirectory, "config.json");
var config = ConfigLoader.Load(configPath);
var rules = RuleFactory.Create(config);

using var cts = new CancellationTokenSource();
if (config.Mode == SearchMode.Timeout)
    cts.CancelAfter(TimeSpan.FromSeconds(config.TimeoutSeconds));

var gate = new ManualResetEventSlim(true); // true = otevřená brána = běží
var solver = new Solver(config, rules, gate);
var queue = new ConcurrentQueue<Schedule>(solver.CreateTasks());

long found = 0;
var workers = new List<Worker>();
for (int i = 1; i <= config.Threads; i++)
{
    workers.Add(new Worker(i, solver, queue, s =>
    {
        long current = Interlocked.Increment(ref found);
        if (config.Mode == SearchMode.Limit && current >= config.LimitN)
            cts.Cancel();
    }, gate, cts.Token));
}

var sw = System.Diagnostics.Stopwatch.StartNew();
workers.ForEach(w => w.Start());

// Hlavní vlákno: mezerník přepíná pauzu, 's' vypíše stav, 'q' ukončí.
while (workers.Any(w => w.State != WorkerState.Finished))
{
    if (Console.KeyAvailable)
    {
        var key = Console.ReadKey(true).Key;
        if (key == ConsoleKey.Spacebar)
        {
            if (gate.IsSet) { gate.Reset(); Console.WriteLine("PAUZA"); }
            else { gate.Set(); Console.WriteLine("RESUME"); }
        }
        else if (key == ConsoleKey.S)
        {
            foreach (var w in workers)
                Console.WriteLine($"Worker-{w.Id}: {w.State}, úloh={w.TasksDone}, řešení={w.Found}");
        }
        else if (key == ConsoleKey.Q)
        {
            cts.Cancel();
        }
    }
    Thread.Sleep(50);
}

workers.ForEach(w => w.Join());
Console.WriteLine($"Počet řešení: {found}");
Console.WriteLine($"Čas: {sw.Elapsed.TotalSeconds:F2} s");