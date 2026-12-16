// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: DoctorUnavailableRule.cs, pravidlo: lékař nemůže v určité dny

using App.Models;

namespace App.Rules;

public class DoctorUnavailableRule : IRule
{
    public string Name => "Nedostupnost lékaře";

    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        var doctor = config.Doctors.First(d => d.Id == doctorId);
        return !doctor.UnavailableDays.Contains(day + 1); // day je od 0, v JSON od 1
    }
}