namespace App.Models;

public class Config
{
    public int Days { get; set; }
    public List<Doctor> Doctors { get; set; } = new();
    public int DoctorsPerDayShift { get; set; } = 1;
    public int DoctorsPerNightShift { get; set; } = 1;
}