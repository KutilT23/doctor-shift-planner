// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Worker.cs, jedno pracovní vlákno, které si bere úlohy z fronty

using System.Collections.Concurrent;
using App.Models;

namespace App;

public class Worker
{
    private readonly Solver _solver;
    private readonly ConcurrentQueue<Schedule> _queue; // sdílená fronta úloh
    private readonly Action<Schedule> _onSolution;
    private readonly CancellationToken _token;
    private readonly ManualResetEventSlim _gate;
    private Thread? _thread;
    private readonly Action _onFinished;

    public int Id { get; }
    public volatile WorkerState State = WorkerState.Idle; // čte se z jiného vlákna, proto volatile
    private long _found;
    public long Found => Interlocked.Read(ref _found);
    public int TasksDone;

        public Worker(int id, Solver solver, ConcurrentQueue<Schedule> queue,
                  Action<Schedule> onSolution, ManualResetEventSlim gate,
                  CancellationToken token, Action onFinished)
    {
        Id = id;
        _solver = solver;
        _queue = queue;
        _onSolution = onSolution;
        _gate = gate;
        _token = token;
        _onFinished = onFinished;
    }

    public void Start()
    {
        _thread = new Thread(Run) { Name = $"Worker-{Id}", IsBackground = true };
        _thread.Start();
    }

    public void Join() => _thread?.Join();

        private void Run()
    {
        Logger.Log("Vlákno spuštěno");
        try
        {
            while (_queue.TryDequeue(out var task))
            {
                State = _gate.IsSet ? WorkerState.Running : WorkerState.Paused;
                Logger.Log("Začátek úlohy");
                _solver.RunTask(task, s =>
                {
                    Interlocked.Increment(ref _found);
                    _onSolution(s);
                }, _token);
                int done = Interlocked.Increment(ref TasksDone);
                Logger.Log($"Konec úlohy č. {done}, řešení celkem {Found}");
            }
        }
        catch (OperationCanceledException) { Logger.Log("Vlákno přerušeno zvenku"); }
        catch (Exception ex) { Logger.Log($"CHYBA: {ex}"); throw; }
        finally
        {
            State = WorkerState.Finished;
            Logger.Log($"Vlákno skončilo, úloh {TasksDone}, řešení {Found}");
            _onFinished();
        }
    }
}