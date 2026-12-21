# Doctor Shift Planner

**Autor:** Tomáš Kutil, C4c
**Škola:** SPŠE Ječná
**Typ práce:** školní projekt, pololetní práce I. (Plánování směn v malé nemocnici), 4. ročník

Konzolová aplikace, která paralelně hledá rozpisy 12hodinových služeb lékařů (denní a noční) podle konfigurace v JSON souboru.

## Spuštění

Hotová aplikace je ve složce `bin` (self-contained, nepotřebuje nainstalované .NET). Spouští se z kořene repozitáře:

```powershell
.\bin\App.exe                      # výchozí konfigurace bin\config.json (VT2)
.\bin\App.exe configs\vu3.json     # jiná situace
```

Ukázkové situace ve složce `configs`: `vt2.json`, `vu3.json`, `o4v.json`, `r5x.json`.

Ze zdrojů: `dotnet run --project src/App`

Vytvoření spustitelné verze:

```powershell
dotnet publish src/App -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o bin
```

## Ovládání

Po spuštění aplikace čeká na příkaz:

| Příkaz | Význam |
|---|---|
| `start` | spustí hledání rozpisů |
| `status` | stav výpočtu a jednotlivých vláken |
| `show [N]` | vypíše prvních N nalezených rozpisů (výchozí 3) |
| `why` | po výpočtu bez řešení vysvětlí, proč řešení neexistuje |
| `pause` / `resume` | pozastaví / obnoví výpočet |
| `restart` | ukončí výpočet a spustí ho znovu |
| `quit` | ukončí aplikaci včetně všech vláken |

## Konfigurace

JSON soubor, dny se číslují od 1. Hlavní položky: `days`, `mode` (`Unlimited`, `Limit` + `limitN`, `Timeout` + `timeoutSeconds`), `threads`, počty lékařů na službu (`doctorsPerDayShift`, `doctorsPerNightShift`, `weekdayDayDoctors`, `weekendDayDoctors`), kvalifikace (`requiredQualification`, `requiredQualifiedPerShift`) a `doctors` s omezeními (`unavailableDays`, `vacationDays`, `onlyDay`, `onlyNight`, `minShifts`, `maxShifts`, `mustWorkWith`, `cannotWorkWith`, `maxConsecutiveNights`, `maxConsecutiveDays` a další).

## Logy

Každý běh zapisuje `log_<datum>_<čas>.txt` vedle programu (čas, jméno vlákna, událost).

## Testy

```powershell
dotnet test test/App.Tests
```

## Struktura

`src/` zdrojové kódy, `test/` testy, `doc/` dokumentace, `bin/` spustitelná verze, `configs/` ukázkové situace, `lib/` cizí kód (žádný).
