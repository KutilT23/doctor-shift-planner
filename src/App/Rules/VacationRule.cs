// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: VacationRule.cs, pravidlo: dovolená a omezení typu služby po obdobích

using App.Models;

namespace App.Rules;

public class VacationRule : IRule
{
    public string Name => "Dovolená a období";

    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        var d = config.Doctors.First(x => x.Id == doctorId);
        int dayNo = day + 1; // v konfiguraci se dny číslují od 1

        if (d.VacationDays.Contains(dayNo)) return false;
        if (d.OnlyDayUntilDay != null && dayNo <= d.OnlyDayUntilDay && type == ShiftType.Night) return false;
        if (d.OnlyNightUntilDay != null && dayNo <= d.OnlyNightUntilDay && type == ShiftType.Day) return false;
        if (d.OnlyDayFromDay != null && dayNo >= d.OnlyDayFromDay && type == ShiftType.Night) return false;
        if (d.OnlyNightFromDay != null && dayNo >= d.OnlyNightFromDay && type == ShiftType.Day) return false;
        return true;
    }
}