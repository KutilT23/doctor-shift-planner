// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: SolverRunner.cs, jednoduché synchronní spuštění výpočtu (využívají testy)

using App.Models;
using App.Rules;

namespace App;

public static class SolverRunner
{
    // Spustí výpočet na jednom vlákně a vrátí počet nalezených řešení.
    public static long CountSolutions(Config config)
    {
        var rules = RuleFactory.Create(config);
        using var gate = new ManualResetEventSlim(true);
        var solver = new Solver(config, rules, gate);
        long total = 0;
        foreach (var task in solver.CreateTasks())
            total += solver.RunTask(task, _ => { }, CancellationToken.None);
        return total;
    }
}