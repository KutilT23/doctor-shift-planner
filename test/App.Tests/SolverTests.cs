// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: SolverTests.cs, jednotkové testy solveru a pravidel

using App;
using App.Models;
using App.Rules;
using Xunit;

namespace App.Tests;

public class SolverTests
{
    private static Config Make(int days, params Doctor[] doctors) => new()
    {
        Days = days,
        Doctors = doctors.ToList()
    };

    private static Doctor D(int id, string name) => new() { Id = id, Name = name };

    [Fact]
    public void VO1_TwoDoctorsTwoDays_HasTwoSolutions()
    {
        var cfg = Make(2, D(1, "Adam"), D(2, "Barbora"));
        Assert.Equal(2, SolverRunner.CountSolutions(cfg));
    }

    [Fact]
    public void ThreeDoctorsThreeDays_Has96Solutions()
    {
        var cfg = Make(3, D(1, "Adam"), D(2, "Barbora"), D(3, "Cyril"));
        Assert.Equal(96, SolverRunner.CountSolutions(cfg));
    }

    [Fact]
    public void NotEnoughDoctors_HasNoSolution()
    {
        // Jeden lékař nemůže obsadit denní i noční službu ve stejný den.
        var cfg = Make(1, D(1, "Adam"));
        Assert.Equal(0, SolverRunner.CountSolutions(cfg));
    }

    [Fact]
    public void UnavailableDoctor_IsRejectedOnThatDayOnly()
    {
        var adam = D(1, "Adam");
        adam.UnavailableDays.Add(1); // v konfiguraci se dny číslují od 1
        var cfg = Make(2, adam, D(2, "Barbora"));
        var s = new Schedule(2);
        Assert.False(new DoctorUnavailableRule().CanAssign(s, cfg, 0, ShiftType.Day, 1));
        Assert.True(new DoctorUnavailableRule().CanAssign(s, cfg, 1, ShiftType.Day, 1));
    }

    [Fact]
    public void NoDayAfterNight_RejectsDayShiftAfterNight()
    {
        var cfg = Make(2, D(1, "Adam"), D(2, "Barbora"));
        var s = new Schedule(2);
        s.Get(0, ShiftType.Night).Add(1);
        Assert.False(new NoDayAfterNightRule().CanAssign(s, cfg, 1, ShiftType.Day, 1));
        Assert.True(new NoDayAfterNightRule().CanAssign(s, cfg, 1, ShiftType.Day, 2));
    }

    [Fact]
    public void MaxOneShiftPerDay_RejectsSecondShiftSameDay()
    {
        var cfg = Make(1, D(1, "Adam"), D(2, "Barbora"));
        var s = new Schedule(1);
        s.Get(0, ShiftType.Day).Add(1);
        Assert.False(new MaxOneShiftPerDayRule().CanAssign(s, cfg, 0, ShiftType.Night, 1));
    }

    [Fact]
    public void MaxShifts_StopsAssigningAfterLimit()
    {
        var adam = D(1, "Adam");
        adam.MaxShifts = 1;
        var cfg = Make(2, adam, D(2, "Barbora"));
        var s = new Schedule(2);
        s.Get(0, ShiftType.Day).Add(1);
        Assert.False(new ShiftCountRule().CanAssign(s, cfg, 1, ShiftType.Day, 1));
    }

    [Fact]
    public void ForbiddenPair_IsRejected()
    {
        var b = D(2, "Barbora");
        b.CannotWorkWith.Add(3);
        var cfg = Make(1, D(1, "Adam"), b, D(3, "Cyril"));
        var s = new Schedule(1);
        s.Get(0, ShiftType.Day).Add(3);
        Assert.False(new PairRule().CanAssign(s, cfg, 0, ShiftType.Day, 2));
    }

    [Fact]
    public void Schedule_CloneIsIndependent()
    {
        var s = new Schedule(1);
        s.Get(0, ShiftType.Day).Add(1);
        var c = s.Clone();
        c.Get(0, ShiftType.Day).Add(2);
        Assert.Single(s.Get(0, ShiftType.Day));
    }
}