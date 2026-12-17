// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Solver.cs, backtracking, který hledá rozpisy služeb (sekvenčně i paralelně)

using App.Models;
using App.Rules;

namespace App;

public class Solver
{
    private readonly Config _config;
    private readonly List<IRule> _rules;
    private int _count; // sdílené počítadlo, mění se jen přes Interlocked

    public Solver(Config config, List<IRule> rules)
    {
        _config = config;
        _rules = rules;
    }

    // Sekvenční verze (jedno vlákno), hodí se na porovnání s paralelní.
    public int Solve(Action<Schedule> onSolution, CancellationToken token)
    {
        _count = 0;
        Fill(new Schedule(_config.Days), 0, onSolution, token);
        return _count;
    }

    // Paralelní verze: úlohy se rozdělí podle obsazení první denní služby.
    public int SolveParallel(Action<Schedule> onSolution, CancellationToken token)
    {
        _count = 0;

        // Úlohy = všechna platná obsazení první (denní) služby prvního dne.
        var tasks = new List<Schedule>();
        CollectFirstShift(new Schedule(_config.Days), _config.DoctorsPerDayShift, 0, tasks);

        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = _config.Threads,
            CancellationToken = token
        };

        try
        {
            Parallel.ForEach(tasks, options, start =>
            {
                Fill(start, 1, onSolution, token); // slot 1 = noční služba dne 1
            });
        }
        catch (OperationCanceledException) { /* Limit nebo Timeout, je to v pořádku */ }

        return _count;
    }

    // Vygeneruje všechna platná obsazení první (denní) služby.
    private void CollectFirstShift(Schedule schedule, int needed, int startIdx, List<Schedule> result)
    {
        if (needed == 0)
        {
            result.Add(schedule.Clone());
            return;
        }
        for (int i = startIdx; i < _config.Doctors.Count; i++)
        {
            int id = _config.Doctors[i].Id;
            if (!_rules.All(r => r.CanAssign(schedule, _config, 0, ShiftType.Day, id))) continue;
            var list = schedule.Get(0, ShiftType.Day);
            list.Add(id);
            CollectFirstShift(schedule, needed - 1, i + 1, result);
            list.RemoveAt(list.Count - 1);
        }
    }

    // slot = pořadové číslo služby: 0 = den 0 denní, 1 = den 0 noční, 2 = den 1 denní, ...
    private void Fill(Schedule schedule, int slot, Action<Schedule> onSolution, CancellationToken token)
    {
        if (token.IsCancellationRequested) return; // někdo požádal o ukončení

        if (slot == _config.Days * 2)
        {
            // Hotový rozpis musí projít i kontrolou pravidel typu "minimum".
            if (!_rules.All(r => r.IsValid(schedule, _config))) return;

            Interlocked.Increment(ref _count); // bezpečné i při více vláknech
            onSolution(schedule);
            return;
        }

        int day = slot / 2;
        var type = slot % 2 == 0 ? ShiftType.Day : ShiftType.Night;
        int needed = type == ShiftType.Day ? _config.DoctorsPerDayShift : _config.DoctorsPerNightShift;

        FillShift(schedule, slot, day, type, needed, 0, onSolution, token);
    }

    // Vybírá 'needed' lékařů pro jednu službu. Index lékaře roste, aby se
    // stejná dvojice neprobírala dvakrát (A,B a B,A).
    private void FillShift(Schedule schedule, int slot, int day, ShiftType type,
                           int needed, int startIdx, Action<Schedule> onSolution,
                           CancellationToken token)
    {
        if (token.IsCancellationRequested) return;

        if (needed == 0)
        {
            Fill(schedule, slot + 1, onSolution, token);
            return;
        }

        for (int i = startIdx; i < _config.Doctors.Count; i++)
        {
            int id = _config.Doctors[i].Id;
            if (!_rules.All(r => r.CanAssign(schedule, _config, day, type, id))) continue;

            var list = schedule.Get(day, type);
            list.Add(id);                                   // zkusíme
            FillShift(schedule, slot, day, type, needed - 1, i + 1, onSolution, token);
            list.RemoveAt(list.Count - 1);                  // vrátíme zpět (backtrack)
        }
    }
}