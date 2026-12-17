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
        try
        {
            // Dokud ve frontě něco je, vezmi úlohu a zpracuj ji.
            while (_queue.TryDequeue(out var task))
            {
                State = _gate.IsSet ? WorkerState.Running : WorkerState.Paused;
                long n = _solver.RunTask(task, s =>
                {
                    Interlocked.Increment(ref _found);
                    _onSolution(s);
                }, _token);
                Interlocked.Increment(ref TasksDone);
            }
        }
        catch (OperationCanceledException) { /* ukončeno zvenku, je to v pořádku */ }
        finally
        {
            State = WorkerState.Finished;
            _onFinished();
        }
    }
}