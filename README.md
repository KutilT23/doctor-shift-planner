# Doctor Shift Planner

**Autor:** Tomáš Kutil, C4c
**Škola:** SPŠE Ječná
**Typ práce:** školní projekt, pololetní práce I. (Plánování směn v malé nemocnici), 4. ročník

Konzolová aplikace, která paralelně hledá rozpisy 12hodinových služeb lékařů (denní a noční) podle konfigurace v JSON souboru.

## Požadavky

- Windows x64
- Hotová verze `bin/App.exe` (self-contained) nepotřebuje nic dalšího.
- Pro sestavení ze zdrojů je potřeba .NET SDK (verze viz `src/App/App.csproj`).

## Spuštění

```powershell
bin\App.exe                 # použije config.json vedle programu
bin\App.exe moje.json       # použije zadaný konfigurační soubor
```

Ze zdrojů:

```powershell
dotnet run --project src/App
```

## Ovládání

Po spuštění aplikace nic nepočítá sama, čeká na příkaz:

| Příkaz | Význam |
|---|---|
| `start` | spustí hledání rozpisů podle konfigurace |
| `status` | stav výpočtu a jednotlivých vláken |
| `show [N]` | vypíše prvních N nalezených rozpisů (výchozí 3) |
| `why` | po výpočtu bez řešení vysvětlí, proč řešení neexistuje |
| `pause` / `resume` | pozastaví / obnoví výpočet |
| `restart` | ukončí výpočet a spustí ho znovu od začátku |
| `quit` | ukončí aplikaci včetně všech vláken |

## Konfigurace

Soubor JSON, dny se číslují od 1. Hlavní položky:

- `days`: počet dní plánovaného období
- `mode`: `Unlimited` (všechna řešení), `Limit` (s `limitN`), `Timeout` (s `timeoutSeconds`)
- `threads`: počet pracovních vláken
- `doctorsPerDayShift`, `doctorsPerNightShift`, případně `weekdayDayDoctors`, `weekendDayDoctors`: počty lékařů na službě
- `requiredQualification`, `requiredQualifiedPerShift`: kvalifikace na službě
- `doctors`: seznam lékařů s omezeními, např. `unavailableDays`, `vacationDays`, `onlyDay`, `onlyNight`, `minShifts`, `maxShifts`, `mustWorkWith`, `cannotWorkWith`, `maxConsecutiveNights`, `maxConsecutiveDays`

Ukázka (VT2):

```json
{
  "days": 7,
  "mode": "Unlimited",
  "threads": 4,
  "doctors": [
    { "id": 1, "name": "Adam", "unavailableDays": [1, 3] },
    { "id": 2, "name": "Barbora", "unavailableDays": [6, 7] }
  ]
}
```

## Logy

Každý běh zapisuje soubor `log_<datum>_<čas>.txt` vedle programu. Řádek obsahuje čas, jméno vlákna a událost.

## Testy

```powershell
dotnet test test/App.Tests
```

## Struktura repozitáře

- `src/`: zdrojové kódy
- `test/`: jednotkové testy
- `doc/`: dokumentace
- `bin/`: spustitelná verze
- `lib/`: cizí kód (zatím žádný)
