# UsingAvaloniaProject

## Zweck

Kleiner Demo-/Testlauf für den Avalonia-Pfad von Woopec. Er ruft `Frontend.Initialize(args)` auf und zeigt, wie `WoopecMain()` mit `Woopec.Graphics` benutzt wird.

## Status

Aktiv. Empfohlener manueller Testlauf für Avalonia.

## Abhängigkeiten

- `ProjectReference` auf `../Woopec.Graphics.Avalonia`
- `ProjectReference` auf `../Woopec.Graphics`
- `TargetFramework`: `net9.0`

## Ausführen

In Visual Studio `UsingAvaloniaProject` als Startprojekt setzen und debuggen/starten.

Alternativ:

```bash
dotnet run --project UsingAvaloniaProject
```

## Hinweis: `--one_process` in `launchSettings.json`

`Properties/launchSettings.json` enthält zwei Startprofile:

- **`Debug (one process)`** (mit `--one_process`): Frontend und Backend laufen in **einem** Prozess. Breakpoints in beiden Teilen greifen — das ist der richtige Modus zum Debuggen des Avalonia-Codes.
- **`User mode (two processes)`** (ohne Parameter): **Normalverhalten** — das Programm startet für die Ausgabe einen zweiten Prozess. Genau dieses Verhalten muss getestet werden, wenn man das Programm aus Nutzersicht prüft (z. B. Animationsreihenfolge, Channel-Kommunikation).

Faustregel: Beim Debuggen des Avalonia-Codes das erste Profil wählen, für Tests aus Nutzersicht das zweite. Vor dem ersten Release an Einsteiger sollte `--one_process` aus dem Standardprofil entfernt werden.
