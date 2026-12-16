// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: SearchMode.cs, režim hledání (bez omezení, limit počtu, časový limit)

namespace App.Models;

public enum SearchMode { Unlimited, Limit, Timeout }