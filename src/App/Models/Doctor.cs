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
}