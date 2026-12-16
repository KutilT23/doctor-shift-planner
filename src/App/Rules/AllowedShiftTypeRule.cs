// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: AllowedShiftTypeRule.cs, pravidlo: lékař smí jen denní nebo jen noční

using App.Models;

namespace App.Rules;

public class AllowedShiftTypeRule : IRule
{
    public string Name => "Povolený typ služby";

    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        var doctor = config.Doctors.First(d => d.Id == doctorId);
        if (doctor.OnlyNight && type == ShiftType.Day) return false;
        if (doctor.OnlyDay && type == ShiftType.Night) return false;
        return true;
    }
}