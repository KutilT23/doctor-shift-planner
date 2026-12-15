// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Config.cs, datový model konfigurace (počet dní, lékaři, počty lidí na službu)

namespace App.Models;

public class Config
{
    public int Days { get; set; }
    public List<Doctor> Doctors { get; set; } = new();
    public int DoctorsPerDayShift { get; set; } = 1;
    public int DoctorsPerNightShift { get; set; } = 1;
}