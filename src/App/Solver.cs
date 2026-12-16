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

    public Solver(Config config, List<IRule> rules)
    {
        _config = config;
        _rules = rules;
    }

    // Hledá řešení, dokud není token zrušen (Limit i Timeout ruší token zvenku).
    public int Solve(Action<Schedule> onSolution, CancellationToken token)
    {
        var schedule = new Schedule(_config.Days);
        int count = 0;
        Fill(schedule, 0, onSolution, token, ref count);
        return count;
    }

    // slot = pořadové číslo služby: 0 = den 0 denní, 1 = den 0 noční, 2 = den 1 denní, ...
    private void Fill(Schedule schedule, int slot, Action<Schedule> onSolution,
                      CancellationToken token, ref int count)
    {
        if (token.IsCancellationRequested) return; // někdo požádal o ukončení

        if (slot == _config.Days * 2)
        {
            // Hotový rozpis musí projít i kontrolou pravidel typu "minimum".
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

    // Vybírá 'needed' lékařů pro jednu službu. Index lékaře roste, aby se
    // stejná dvojice neprobírala dvakrát (A,B a B,A).
    private void FillShift(Schedule schedule, int slot, int day, ShiftType type,
                           int needed, int startIdx, Action<Schedule> onSolution,
                           CancellationToken token, ref int count)
    {
        if (token.IsCancellationRequested) return;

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
            list.Add(id);                                   // zkusíme
            FillShift(schedule, slot, day, type, needed - 1, i + 1, onSolution, token, ref count);
            list.RemoveAt(list.Count - 1);                  // vrátíme zpět (backtrack)
        }
    }
}