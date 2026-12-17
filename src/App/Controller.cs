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

            _found = 0;
            _cts = new CancellationTokenSource();
            if (_config.Mode == SearchMode.Timeout)
                _cts.CancelAfter(TimeSpan.FromSeconds(_config.TimeoutSeconds));

            _gate = new ManualResetEventSlim(true); // otevřená = běží
            var solver = new Solver(_config, _rules, _gate);
            var queue = new ConcurrentQueue<Schedule>(solver.CreateTasks());

            var cts = _cts; // lokální kopie pro lambdu
            _finishedWorkers = 0;
            _workers = new List<Worker>();
            for (int i = 1; i <= _config.Threads; i++)
            {
                _workers.Add(new Worker(i, solver, queue, s =>
                {
                    long current = Interlocked.Increment(ref _found);
                    if (_config.Mode == SearchMode.Limit && current >= _config.LimitN)
                        cts.Cancel();
            }, _gate, cts.Token, OnWorkerFinished));
            }

            _sw.Restart();
                _started = true;
            _workers.ForEach(w => w.Start());
            Console.WriteLine("Spuštěno.");
        }
    }

        public void Pause()
    {
        if (!IsRunning) { Console.WriteLine("Nic neběží."); return; }
        if (IsPaused) { Console.WriteLine("Výpočet už je pozastaven."); return; }
        _gate!.Reset();
        Console.WriteLine("Pozastaveno.");
    }

        public void Resume()
    {
        if (!IsRunning) { Console.WriteLine("Nic neběží."); return; }
        if (!IsPaused) { Console.WriteLine("Výpočet není pozastaven."); return; }
        _gate!.Set();
        Console.WriteLine("Obnoveno.");
    }

    // Ukončí všechna vlákna a počká na ně.
   public void Stop()
    {
        lock (_lock)
        {
            if (!_started) return;
            _cts!.Cancel();
            _gate!.Set(); // probudí případně pozastavená vlákna, ať se mohou ukončit
            _workers.ForEach(w => w.Join());
            _started = false;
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
      private void OnWorkerFinished()
    {
        if (Interlocked.Increment(ref _finishedWorkers) == _config.Threads)
        {
             _sw.Stop();
            Console.WriteLine();
            Console.WriteLine($"Výpočet dokončen: řešení {Interlocked.Read(ref _found)}, čas {_sw.Elapsed.TotalSeconds:F2} s");
            Console.Write("> ");
        }
    }
}