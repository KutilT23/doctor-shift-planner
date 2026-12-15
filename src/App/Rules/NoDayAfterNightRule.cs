// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: NoDayAfterNightRule.cs, pravidlo: po noční službě nesmí následovat denní

using App.Models;

namespace App.Rules;

public class NoDayAfterNightRule : IRule
{
    public string Name => "Po noční nesmí denní";

    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        if (type != ShiftType.Day || day == 0) return true;
        return !schedule.Get(day - 1, ShiftType.Night).Contains(doctorId);
    }
}