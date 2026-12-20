# AGENTS.md

## Rahmen

- Avalonia `11.3.x`, .NET `9.0`.
- `Avalonia.Markup.Declarative` ist im Einsatz; das Projekt arbeitet C#-basiert/MVU-artig, nicht primär mit XAML.
- Einstiegspunkt ist `Frontend.Initialize(args)`; UI-Komponenten liegen u. a. in `MainView.cs`, `WoopecGraphicsComponent.cs` und `CanvasContent/`.

## Regeln

- UI-Details nur in diesem Projekt; keine WPF-/WinForms-Abhängigkeiten.
- Kommunikation mit dem Core läuft über `Woopec.Graphics.Internal`-Interfaces, nicht über direkte WPF-Analogien.
- Avalonia-Animationen haben andere Mechanismen als WPF. Vor Annahmen WPF-`Completed`-Events o. ä. prüfen; Notizen stehen in `../InternalDocumentation/003_AvaloniaMisc.md`.
- Neue Tests gehören in `../Woopec.Graphics.Avalonia.UnitTests`.

## Testen

```bash
dotnet test Woopec.Graphics.Avalonia.UnitTests
```
