// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: MaxOneShiftPerDayRule.cs, pravidlo: lékař má max. jednu službu denně

using App.Models;

namespace App.Rules;

public class MaxOneShiftPerDayRule : IRule
{
    public string Name => "Max jedna služba denně";

    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        var other = type == ShiftType.Day ? ShiftType.Night : ShiftType.Day;
        return !schedule.Get(day, other).Contains(doctorId);
    }
}