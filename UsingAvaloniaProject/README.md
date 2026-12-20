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

## Hinweis

`Properties/launchSettings.json` enthält aktuell `--one_process`. Damit läuft die Ausgabe in einem Prozess, auch wenn ein Debugger attached ist. Für Einsteiger ist das später nicht das gewünschte Verhalten, aber zum Debuggen des Avalonia-Codes ist es einfacher.
