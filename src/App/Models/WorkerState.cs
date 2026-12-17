// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: WorkerState.cs, stav pracovního vlákna

namespace App.Models;

public enum WorkerState { Idle, Running, Paused, Finished }