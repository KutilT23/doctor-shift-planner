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

}