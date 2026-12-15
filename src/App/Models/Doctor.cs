namespace App.Models;

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsCertified { get; set; }
    public HashSet<string> Qualifications { get; set; } = new();
}