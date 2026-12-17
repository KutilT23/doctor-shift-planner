// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Schedule.cs, datový model rozpisu (den × typ služby → seznam lékařů)

namespace App.Models;

public class Schedule
{
    public int Days { get; }
    private readonly List<int>[,] _slots;

    public Schedule(int days)
    {
        Days = days;
        _slots = new List<int>[days, 2];
        for (int d = 0; d < days; d++)
            for (int s = 0; s < 2; s++)
                _slots[d, s] = new List<int>();
    }

        // Spočítá, kolik služeb má lékař v dosud vyplněném rozpisu.
    public int CountShifts(int doctorId)
    {
        int count = 0;
        for (int d = 0; d < Days; d++)
        {
            if (_slots[d, 0].Contains(doctorId)) count++;
            if (_slots[d, 1].Contains(doctorId)) count++;
        }
        return count;
    }
        // Vytvoří nezávislou kopii rozpisu (každé vlákno pracuje s vlastní).
    public Schedule Clone()
    {
        var copy = new Schedule(Days);
        for (int d = 0; d < Days; d++)
            for (int s = 0; s < 2; s++)
                copy._slots[d, s].AddRange(_slots[d, s]);
        return copy;
    }

    public List<int> Get(int day, ShiftType type) => _slots[day, (int)type];
}