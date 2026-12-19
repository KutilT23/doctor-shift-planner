// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: WeeklyShiftRule.cs, pravidlo: min./max. počet služeb v každém týdnu

using App.Models;

namespace App.Rules;

public class WeeklyShiftRule : IRule
{
    public string Name => "Služby za týden";

    private static int CountInWeek(Schedule s, int week, int doctorId)
    {
        int c = 0;
        for (int d = week * 7; d < Math.Min(s.Days, week * 7 + 7); d++)
        {
            if (s.Get(d, ShiftType.Day).Contains(doctorId)) c++;
            if (s.Get(d, ShiftType.Night).Contains(doctorId)) c++;
        }
        return c;
    }

    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        var d = config.Doctors.First(x => x.Id == doctorId);
        if (d.MaxShiftsPerWeek == null) return true;
        return CountInWeek(schedule, day / 7, doctorId) < d.MaxShiftsPerWeek;
    }

    public bool IsValid(Schedule schedule, Config config)
    {
        int weeks = (schedule.Days + 6) / 7;
        foreach (var d in config.Doctors.Where(x => x.MinShiftsPerWeek != null))
            for (int w = 0; w < weeks; w++)
                if (CountInWeek(schedule, w, d.Id) < d.MinShiftsPerWeek) return false;
        return true;
    }
}