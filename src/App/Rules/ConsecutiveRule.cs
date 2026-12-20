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
        var d = config.Doctors.First(x => x.Id == doctorId);

        // Max. dnů za sebou (jakákoli služba).
        int maxDays = d.MaxConsecutiveDays ?? 0;
        if (maxDays > 0)
        {
            int run = 0;
            for (int i = day - 1; i >= 0 &&
                 (schedule.Get(i, ShiftType.Day).Contains(doctorId) || schedule.Get(i, ShiftType.Night).Contains(doctorId)); i--)
                run++;
            if (run >= maxDays) return false;
        }

        // Max. nocí za sebou.
        if (type != ShiftType.Night) return true;
        int maxNights = d.MaxConsecutiveNights ?? 0;
        if (maxNights <= 0) return true;

        int streak = 0;
        for (int i = day - 1; i >= 0 && schedule.Get(i, ShiftType.Night).Contains(doctorId); i--)
            streak++;
        return streak < maxNights;
    }
}