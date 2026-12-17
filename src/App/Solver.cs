// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Solver.cs, backtracking, který hledá rozpisy služeb

using App.Models;
using App.Rules;

namespace App;

public class Solver
{
    private readonly Config _config;
    private readonly List<IRule> _rules;
    private readonly ManualResetEventSlim _gate; // otevřená = běží, zavřená = pauza

    public Solver(Config config, List<IRule> rules, ManualResetEventSlim gate)
    {
        _config = config;
        _rules = rules;
        _gate = gate;
    }

    // Vygeneruje úlohy: všechna platná obsazení první (denní) služby prvního dne.
    public List<Schedule> CreateTasks()
    {
        var tasks = new List<Schedule>();
        CollectFirstShift(new Schedule(_config.Days), _config.DoctorsPerDayShift, 0, tasks);
        return tasks;
    }

    // Zpracuje jednu úlohu. Vrací počet řešení nalezených v této úloze.
    public long RunTask(Schedule start, Action<Schedule> onSolution, CancellationToken token)
    {
        long local = 0;
        Fill(start, 1, onSolution, token, ref local); // slot 1 = noční služba dne 1
        return local;
    }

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

    private void Fill(Schedule schedule, int slot, Action<Schedule> onSolution,
                      CancellationToken token, ref long count)
    {
        token.ThrowIfCancellationRequested(); // ukončení zvenku
        _gate.Wait(token);                    // pauza: vlákno tu čeká, dokud se brána neotevře

        if (slot == _config.Days * 2)
        {
            if (!_rules.All(r => r.IsValid(schedule, _config))) return;
            count++;
            onSolution(schedule);
            return;
        }

        int day = slot / 2;
        var type = slot % 2 == 0 ? ShiftType.Day : ShiftType.Night;
        int needed = type == ShiftType.Day ? _config.DoctorsPerDayShift : _config.DoctorsPerNightShift;

        FillShift(schedule, slot, day, type, needed, 0, onSolution, token, ref count);
    }

    private void FillShift(Schedule schedule, int slot, int day, ShiftType type,
                           int needed, int startIdx, Action<Schedule> onSolution,
                           CancellationToken token, ref long count)
    {
        if (needed == 0)
        {
            Fill(schedule, slot + 1, onSolution, token, ref count);
            return;
        }

        for (int i = startIdx; i < _config.Doctors.Count; i++)
        {
            int id = _config.Doctors[i].Id;
            if (!_rules.All(r => r.CanAssign(schedule, _config, day, type, id))) continue;

            var list = schedule.Get(day, type);
            list.Add(id);
            FillShift(schedule, slot, day, type, needed - 1, i + 1, onSolution, token, ref count);
            list.RemoveAt(list.Count - 1);
        }
    }
}