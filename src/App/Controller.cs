// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Controller.cs, řídí pracovní vlákna: start, pauza, resume, restart, stop, stav

using System.Collections.Concurrent;
using App.Models;
using App.Rules;

namespace App;

public class Controller
{
    private readonly Config _config;
    private readonly List<IRule> _rules;
    private readonly object _lock = new(); // chrání změny stavu řadiče (start/restart/stop)

    private CancellationTokenSource? _cts;
    private ManualResetEventSlim? _gate;
    private List<Worker> _workers = new();
    private System.Diagnostics.Stopwatch _sw = new();
    private long _found;
    private bool _started;
    private int _finishedWorkers;
    private volatile bool _stopping;
    private readonly ConcurrentQueue<Schedule> _samples = new(); // prvních pár nalezených rozpisů
    private Solver? _solver; // poslední použitý solver (pro příkaz why)


   public bool IsRunning =>
        _started && _workers.Any(w => w.State != WorkerState.Finished);
    public bool IsPaused => _gate != null && !_gate.IsSet;

    public Controller(Config config, List<IRule> rules)
    {
        _config = config;
        _rules = rules;
    }

    public void Start()
    {
        lock (_lock)
        {
            if (IsRunning) { Console.WriteLine("Výpočet už běží."); return; }
            if (_started) Stop(); // uklidí předchozí doběhlý výpočet
            _stopping = false;

            _found = 0;
            _samples.Clear(); // smaže ukázky z minulého běhu
            _cts = new CancellationTokenSource();
            if (_config.Mode == SearchMode.Timeout)
                _cts.CancelAfter(TimeSpan.FromSeconds(_config.TimeoutSeconds));

            _gate = new ManualResetEventSlim(true); // otevřená = běží
            var solver = new Solver(_config, _rules, _gate);
            _solver = solver;
            var queue = new ConcurrentQueue<Schedule>(solver.CreateTasks());

            var cts = _cts; // lokální kopie pro lambdu
            _finishedWorkers = 0;
            _workers = new List<Worker>();
            for (int i = 1; i <= _config.Threads; i++)
            {
                _workers.Add(new Worker(i, solver, queue, s =>
                {
                    long current = Interlocked.Increment(ref _found);
                    if (_samples.Count < 10) _samples.Enqueue(s.Clone()); // uložíme kopii
                    if (_config.Mode == SearchMode.Limit && current >= _config.LimitN)
                        cts.Cancel();
                }, _gate, cts.Token, OnWorkerFinished));
            }

            _sw.Restart();
            _started = true;
            _workers.ForEach(w => w.Start());
            Console.WriteLine("Spuštěno.");
            Logger.Log($"START: {_config.Threads} vláken");
        }
    }

        public void Pause()
    {
        if (!IsRunning) { Console.WriteLine("Nic neběží."); return; }
        if (IsPaused) { Console.WriteLine("Výpočet už je pozastaven."); return; }
        _gate!.Reset();
        Logger.Log("PAUZA");
        Console.WriteLine("Pozastaveno.");
    }

        public void Resume()
    {
        if (!IsRunning) { Console.WriteLine("Nic neběží."); return; }
        if (!IsPaused) { Console.WriteLine("Výpočet není pozastaven."); return; }
        _gate!.Set();
        Logger.Log("RESUME");
        Console.WriteLine("Obnoveno.");
    }

    // Ukončí všechna vlákna a počká na ně.
   public void Stop()
    {
        lock (_lock)
        {
            if (!_started) return;
            _stopping = true;
            _cts!.Cancel();
            _gate!.Set(); // probudí případně pozastavená vlákna, ať se mohou ukončit
            _workers.ForEach(w => w.Join());
            _started = false;
            Logger.Log("STOP: vlákna ukončena");
            _cts.Dispose();
        }
    }

    // Restart = zastavit a začít znovu od začátku.
    public void Restart()
    {
        Stop();
        Start();
    }

    public void Status()
    {
        if (_workers.Count == 0) { Console.WriteLine("Výpočet ještě nebyl spuštěn."); return; }

        Console.WriteLine($"Stav: {(IsPaused ? "PAUZA" : IsRunning ? "BĚŽÍ" : "HOTOVO")}, " +
                          $"čas {_sw.Elapsed.TotalSeconds:F1} s, řešení {Interlocked.Read(ref _found)}");
        foreach (var w in _workers)
            Console.WriteLine($"  Worker-{w.Id}: {w.State}, úloh={w.TasksDone}, řešení={w.Found}");
    }
    public void Show(int count)
    {
        if (_samples.IsEmpty) { Console.WriteLine("Zatím žádné řešení."); return; }

        string Names(List<int> ids) =>
            string.Join(",", ids.Select(id => _config.Doctors.First(x => x.Id == id).Name));

        int n = 0;
        foreach (var s in _samples.Take(count))
        {
            Console.WriteLine($"Řešení {++n}:");
            for (int d = 0; d < s.Days; d++)
                Console.WriteLine($"  Den {d + 1}: denní={Names(s.Get(d, ShiftType.Day))}  noční={Names(s.Get(d, ShiftType.Night))}");
        }
    }
        // Vysvětlí, proč nebylo nalezeno řešení: kde se výpočet zasekl a kdo byl vyřazen kterým pravidlem.
    public void Why()
    {
        if (_solver == null) { Console.WriteLine("Výpočet ještě nebyl spuštěn."); return; }
        if (IsRunning) { Console.WriteLine("Počkej na doběh výpočtu."); return; }
        if (_config.Mode == SearchMode.Timeout && _sw.Elapsed.TotalSeconds >= _config.TimeoutSeconds)
        {
            Console.WriteLine("Výpočet skončil časovým limitem, nelze říct, zda řešení existuje.");
            return;
        }
        if (Interlocked.Read(ref _found) > 0) { Console.WriteLine("Řešení existuje, není co vysvětlovat."); return; }

        int slot = _solver.DeepestSlot;
        var schedule = _solver.DeepestSchedule;
        if (schedule == null || slot < 0) { Console.WriteLine("Nejsou k dispozici data."); return; }

        // Nejhlubší dosažený slot je ten, který se nepodařilo obsadit.
        int day = slot / 2;
        var type = slot % 2 == 0 ? ShiftType.Day : ShiftType.Night;
        if (slot >= _config.Days * 2) { Console.WriteLine("Rozpis se podařilo sestavit celý, ale neprošel závěrečnou kontrolou."); return; }

        int needed = _config.Needed(day, type);
        var onShift = schedule.Get(day, type).ToList();
        var available = new List<string>();
        var excluded = new List<string>();

        foreach (var d in _config.Doctors)
        {
            var rule = _rules.FirstOrDefault(r => !r.CanAssign(schedule, _config, day, type, d.Id));
            if (rule == null) available.Add(d.Name);
            else excluded.Add($"{d.Name} ({rule.Name})");
        }

        Console.WriteLine($"Řešení neexistuje. Nejdál se výpočet dostal na den {day + 1}, {(type == ShiftType.Day ? "denní" : "noční")} službu.");
        Console.WriteLine($"Potřeba lékařů: {needed}, dostupných: {available.Count} ({string.Join(", ", available)}).");
        if (excluded.Count > 0)
            Console.WriteLine($"Vyřazeni: {string.Join("; ", excluded)}.");
        Logger.Log($"WHY: den {day + 1} {type}, potřeba {needed}, dostupných {available.Count}");
    }
    private void OnWorkerFinished()
    {
        if (Interlocked.Increment(ref _finishedWorkers) == _config.Threads)
        {
            _sw.Stop();
            Logger.Log($"Všechna vlákna doběhla, řešení {Interlocked.Read(ref _found)}, čas {_sw.Elapsed.TotalSeconds:F2} s");
            if (_stopping) return; // při restartu a quit nic nevypisuj
            Console.WriteLine();
            Console.WriteLine($"Výpočet dokončen: řešení {Interlocked.Read(ref _found)}, čas {_sw.Elapsed.TotalSeconds:F2} s");
            Console.Write("> ");
        }
    }
}