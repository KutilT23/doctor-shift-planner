// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: QualificationRule.cs, pravidlo: na službě musí být dost lékařů s kvalifikací

using App.Models;

namespace App.Rules;

public class QualificationRule : IRule
{
    public string Name => "Kvalifikace na službě";

    // Při skládání nic nezakazujeme (kvalifikovaný může přijít později),
    // kontroluje se hotový rozpis.
    public bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId) => true;

    public bool IsShiftValid(Schedule schedule, Config config, int day, ShiftType type)
    {
        if (config.RequiredQualifiedPerShift <= 0 || config.RequiredQualification == "") return true;
        int qualified = schedule.Get(day, type)
            .Count(id => config.Doctors.First(x => x.Id == id)
                .Qualifications.Contains(config.RequiredQualification));
        return qualified >= config.RequiredQualifiedPerShift;
    }
}