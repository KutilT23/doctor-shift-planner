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
    public SearchMode Mode { get; set; } = SearchMode.Unlimited;
    public int LimitN { get; set; } = 0;          // pro režim Limit
    public int TimeoutSeconds { get; set; } = 0;  // pro režim Timeout
    public int Threads { get; set; } = 4; // počet pracovních vláken
    public string RequiredQualification { get; set; } = "";
    public int RequiredQualifiedPerShift { get; set; } = 0;
    public int WeekdayDayDoctors { get; set; } = 0;     // 0 = použij DoctorsPerDayShift
    public int WeekendDayDoctors { get; set; } = 0;
    public int WeekdayNightDoctors { get; set; } = 0;
    public int WeekendNightDoctors { get; set; } = 0;
    public int? FirstDayOfWeek { get; set; }            // 1 = den 1 je pondělí (výchozí)

    public int Needed(int day, ShiftType type)
    {
        bool weekend = (day % 7) >= 5; // dny 6 a 7 v týdnu = víkend
        int w = type == ShiftType.Day
            ? (weekend ? WeekendDayDoctors : WeekdayDayDoctors)
            : (weekend ? WeekendNightDoctors : WeekdayNightDoctors);
        if (w > 0) return w;
        return type == ShiftType.Day ? DoctorsPerDayShift : DoctorsPerNightShift;
    }
}