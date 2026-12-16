// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: ShiftCountRule.cs, pravidlo: min. a max. počet služeb lékaře

using App.Models;

namespace App.Rules;

public class ShiftCountRule : IRule
{
    public string Name => "Min/max počet služeb";

    // Maximum hlídáme už při skládání, aby se slepé větve uřízly co nejdřív.
    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        var doctor = config.Doctors.First(d => d.Id == doctorId);
        return doctor.MaxShifts == null || schedule.CountShifts(doctorId) < doctor.MaxShifts;
    }

    // Minimum jde ověřit až na hotovém rozpisu.
    public bool IsValid(Schedule schedule, Config config)
    {
        return config.Doctors.All(d => d.MinShifts == null || schedule.CountShifts(d.Id) >= d.MinShifts);
    }
}