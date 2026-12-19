// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: IRule.cs, rozhraní, které implementuje každé pravidlo rozpisu

using App.Models;

namespace App.Rules;

public interface IRule
{
    string Name { get; }

    // Vrací true, pokud je možné do služby (day, type) přidat lékaře doctorId,
    // aniž by se porušilo pravidlo. Rozpis je zatím jen částečně vyplněný.
    bool CanAssign(Schedule schedule, Config config, int day, ShiftType type, int doctorId);

     // Kontrola hotového rozpisu. Výchozí implementace nic nezakazuje,
    // takže ji musí přepsat jen pravidla, která to potřebují.
    bool IsValid(Schedule schedule, Config config) => true;

    // Kontrola hned po obsazení celé služby (day, type). Výchozí: nic nezakazuje.
    bool IsShiftValid(Schedule schedule, Config config, int day, ShiftType type) => true;
}