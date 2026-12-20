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
    private const int SplitSlots = 4; // kolik prvních služeb se rozdělí do úloh
    private int _splitDepth;          // skutečná hloubka (nesmí přesáhnout počet služeb)
    private int _deepestSlot = -1;                  // nejhlubší slot, do kterého se solver dostal
    public int DeepestSlot => Volatile.Read(ref _deepestSlot);
    public Schedule? DeepestSchedule { get; private set; } // kopie rozpisu v tom okamžiku
    private readonly object _deepLock = new();

    public Solver(Config config, List<IRule> rules, ManualResetEventSlim gate)
    {
        _config = config;
        _rules = rules;
        _gate = gate;
        _splitDepth = Math.Min(SplitSlots, config.Days * 2);
    }

    // Vygeneruje úlohy: všechna platná obsazení prvních _splitDepth služeb.
    public List<Schedule> CreateTasks()
    {
        var tasks = new List<Schedule>();
        CollectPrefix(new Schedule(_config.Days), 0, tasks);
        return tasks;
    }

    // Zpracuje jednu úlohu: pokračuje od první neobsazené služby.
    public long RunTask(Schedule start, Action<Schedule> onSolution, CancellationToken token)
    {
        long local = 0;
        Fill(start, _splitDepth, onSolution, token, ref local);
        return local;
    }

    // Rekurzivně obsadí služby 0.._splitDepth-1 a každou platnou kombinaci uloží jako úlohu.
    private void CollectPrefix(Schedule schedule, int slot, List<Schedule> result)
    {
        if (slot == _splitDepth)
        {
            result.Add(schedule.Clone());
            return;
        }

        int day = slot / 2;
        var type = slot % 2 == 0 ? ShiftType.Day : ShiftType.Night;
        int needed = _config.Needed(day, type);
        CollectShift(schedule, slot, day, type, needed, 0, result);
    }

    private void CollectShift(Schedule schedule, int slot, int day, ShiftType type,
                              int needed, int startIdx, List<Schedule> result)
    {
        if (needed == 0)
        {
            if (!_rules.All(r => r.IsShiftValid(schedule, _config, day, type))) return;
            CollectPrefix(schedule, slot + 1, result);
            return;
        }
        for (int i = startIdx; i < _config.Doctors.Count; i++)
        {
            int id = _config.Doctors[i].Id;
            if (!_rules.All(r => r.CanAssign(schedule, _config, day, type, id))) continue;
            var list = schedule.Get(day, type);
            list.Add(id);
            CollectShift(schedule, slot, day, type, needed - 1, i + 1, result);
            list.RemoveAt(list.Count - 1);
        }
    }

    private void Fill(Schedule schedule, int slot, Action<Schedule> onSolution,
                      CancellationToken token, ref long count)
    {
        token.ThrowIfCancellationRequested(); // ukončení zvenku
        _gate.Wait(token);                    // pauza: vlákno tu čeká, dokud se brána neotevře
        RecordDepth(schedule, slot);

        if (slot == _config.Days * 2)
        {
            if (!_rules.All(r => r.IsValid(schedule, _config))) return;
            count++;
            onSolution(schedule);
            return;
        }

        int day = slot / 2;
        var type = slot % 2 == 0 ? ShiftType.Day : ShiftType.Night;
        int needed = _config.Needed(day, type);

        FillShift(schedule, slot, day, type, needed, 0, onSolution, token, ref count);
    }

    private void FillShift(Schedule schedule, int slot, int day, ShiftType type,
                           int needed, int startIdx, Action<Schedule> onSolution,
                           CancellationToken token, ref long count)
    {
        if (needed == 0)
        {
            if (!_rules.All(r => r.IsShiftValid(schedule, _config, day, type))) return;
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
        // Zaznamená, že se vlákno dostalo na daný slot. Kopii rozpisu bereme jen
    // při novém rekordu, takže to výpočet téměř nezpomalí.
    private void RecordDepth(Schedule schedule, int slot)
    {
        if (slot <= Volatile.Read(ref _deepestSlot)) return;
        lock (_deepLock)
        {
            if (slot <= _deepestSlot) return;
            _deepestSlot = slot;
            DeepestSchedule = schedule.Clone();
        }
    }
}