// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: PairRule.cs, pravidla: lékaři, kteří nesmí / musí sloužit spolu

using App.Models;

namespace App.Rules;

public class PairRule : IRule
{
    public string Name => "Dvojice lékařů";

    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId)
    {
        var doctor = config.Doctors.First(d => d.Id == doctorId);
        var onShift = schedule.Get(day, type);
        bool weekday = (day % 7) < 5; // dny 0 až 4 v týdnu = pondělí až pátek

        foreach (var other in onShift)
        {
            var o = config.Doctors.First(d => d.Id == other);

            // Zakázané dvojice: platí oběma směry.
            if (doctor.CannotWorkWith.Contains(other) || o.CannotWorkWith.Contains(doctorId))
                return false;

            // Zakázané dvojice jen ve všední dny (např. Eva a Filip smí spolu jen o víkendu).
            if (weekday && (doctor.CannotWorkWithWeekdays.Contains(other) || o.CannotWorkWithWeekdays.Contains(doctorId)))
                return false;
        }
        return true;
    }
    public bool IsShiftValid(Schedule schedule, Config config, int day, ShiftType type)
    {
        var onShift = schedule.Get(day, type);
        foreach (var id in onShift)
        {
            var doc = config.Doctors.First(x => x.Id == id);
            if (doc.MustWorkWith.Count > 0 && !doc.MustWorkWith.Any(m => onShift.Contains(m)))
                return false;
        }
        return true;
    }
}