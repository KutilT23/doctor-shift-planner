// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: ConsecutiveRule.cs, pravidlo: max. počet nocí za sebou

using App.Models;

namespace App.Rules;

public class ConsecutiveRule : IRule
{
    public string Name => "Noci za sebou";

    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        if (type != ShiftType.Night) return true;
        var d = config.Doctors.First(x => x.Id == doctorId);
        int max = d.MaxConsecutiveNights ?? 0;
        if (max <= 0) return true;

        int streak = 0;
        for (int i = day - 1; i >= 0 && schedule.Get(i, ShiftType.Night).Contains(doctorId); i--)
            streak++;
        return streak < max; // další noc by byla (streak + 1)-tá v řadě
    }
}