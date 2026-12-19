// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: RuleFactory.cs, sestaví seznam pravidel pro solver

using App.Models;

namespace App.Rules;

public static class RuleFactory
{
    // Nová pravidla se přidávají jen sem, solver ani Program se nemění.
        public static List<IRule> Create(Config config) => new()
    {
        new MaxOneShiftPerDayRule(),
        new NoDayAfterNightRule(),
        new DoctorUnavailableRule(),
        new AllowedShiftTypeRule(),
        new ShiftCountRule(),
        new PairRule(),
        new QualificationRule(),
        new VacationRule(),
        new ConsecutiveRule(),
        new WeeklyShiftRule()
    };
}