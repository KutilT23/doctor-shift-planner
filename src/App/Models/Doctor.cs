// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Doctor.cs, datový model lékaře

namespace App.Models;

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsCertified { get; set; }
    public HashSet<string> Qualifications { get; set; } = new();

     public List<int> UnavailableDays { get; set; } = new(); // dny, kdy nemůže (1 = pondělí)
    public bool OnlyNight { get; set; }                     // smí jen noční
    public bool OnlyDay { get; set; }                       // smí jen denní
    public int? MinShifts { get; set; }                     // min. počet služeb celkem (null = bez limitu)
    public int? MaxShifts { get; set; }                     // max. počet služeb celkem (null = bez limitu)
    public List<int> MustWorkWith { get; set; } = new();   // musí sloužit s aspoň jedním z nich
    public List<int> CannotWorkWith { get; set; } = new(); // nesmí sloužit společně s těmito
    public List<int> VacationDays { get; set; } = new();   // dovolená (dny od 1)
    public int? MinShiftsPerWeek { get; set; }             // min. služeb v každém týdnu
    public int? MaxShiftsPerWeek { get; set; }             // max. služeb v každém týdnu
    public int? OnlyDayUntilDay { get; set; }              // do tohoto dne (včetně) jen denní
    public int? OnlyNightUntilDay { get; set; }            // do tohoto dne (včetně) jen noční
    public int? OnlyDayFromDay { get; set; }               // od tohoto dne jen denní
    public int? OnlyNightFromDay { get; set; }             // od tohoto dne jen noční
    public int? MaxConsecutiveNights { get; set; }         // max. nocí za sebou
    public List<int> CannotWorkWithWeekdays { get; set; } = new(); // nesmí spolu ve všední dny
    public int? MaxConsecutiveDays { get; set; }     // max. dnů za sebou se službou (denní nebo noční)
    public int? MinDayShiftsPerWeek { get; set; }    // min. denních služeb v každém týdnu

}