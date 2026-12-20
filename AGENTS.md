# AGENTS.md

## Status quo

- Primärer Fokus ist **Avalonia**: `Woopec.Graphics.Avalonia`, `UsingAvaloniaProject`, `Woopec.Graphics.Avalonia.UnitTests`.
- Avalonia ist **Work in Progress**, aber der bevorzugte Entwicklungs- und Testpfad.
- **WPF ist Legacy/Referenz**: `TurtleWpf`, `UsingTurtleCanvas`, `UsingTurtleCore`, `UsingWoopec`, `TemplatePack`.
  WPF zeigt, wie die Library bisher funktioniert hat. Neue Features nicht mehr dort einbauen.
- `Woopec.Graphics`, `Woopec.Graphics.Interface` und `Woopec.Graphics.Internal` sind **UI-agnostisch** und müssen es bleiben.

## Regeln

- Neue UI-Features nur in `Woopec.Graphics.Avalonia` umsetzen.
- Den Avalonia-Prototyp über `UsingAvaloniaProject` testen.
- Keine WPF-/WinForms-Abhängigkeiten in Core-Projekten einführen.
- `Woopec.Graphics.Avalonia` darf von `Woopec.Graphics.Internal` abhängen, aber nicht von `TurtleWpf`/`Woopec.Wpf`.
- Bei Änderungen an `Woopec.Graphics*` prüfen, ob WPF-Referenzverhalten betroffen ist. Im Zweifel nachfragen.
- Lokale Projekte per `ProjectReference` einbinden, nicht per PackageReference auf lokale Projekte.
- Tests für betroffene Projekte laufen lassen; Avalonia-Tests liegen in `Woopec.Graphics.Avalonia.UnitTests`.

## Session-Ende / Wiedereinstieg

- Beim Wiedereinstieg zuerst [InternalDocumentation/AktuelleArbeit.md](InternalDocumentation/AktuelleArbeit.md) lesen.
- Wenn der User eine Arbeitseinheit beendet oder um Session-Doku bittet, `AktuelleArbeit.md` fortschreiben: `Letzte Session`, `Nächster Schritt`, `Offen/Blocker`.

## Nützliche Einstiegspunkte

- Avalonia-Frontend: [Woopec.Graphics.Avalonia/Frontend.cs](Woopec.Graphics.Avalonia/Frontend.cs)
- Avalonia-Demo: [UsingAvaloniaProject/Program.cs](UsingAvaloniaProject/Program.cs)
- WPF-Referenz: [TurtleWpf/WoopecCanvas.xaml.cs](TurtleWpf/WoopecCanvas.xaml.cs), [TurtleWpf/WpfScreenObjectWriter.cs](TurtleWpf/WpfScreenObjectWriter.cs)
- Architektur: [InternalDocumentation/Architecture.md](InternalDocumentation/Architecture.md)
- Aktueller Avalonia-Stand: [InternalDocumentation/003_AvaloniaMisc.md](InternalDocumentation/003_AvaloniaMisc.md)

## Wenn unklar

Nicht raten. Klären, ob etwas:

- WPF-Referenzverhalten bewahren,
- in Avalonia nachgebaut werden soll,
- oder bewusst entfernt/ersetzt werden soll.

## Solution-Map

- Core: `Woopec.Graphics.Interface` <- `Woopec.Graphics.Internal` <- `Woopec.Graphics`
- Avalonia: `Woopec.Graphics.Avalonia` -> `Woopec.Graphics.Internal`
- WPF/Legacy: `TurtleWpf` -> `Woopec.Graphics`, `Woopec.Graphics.Internal`, `Woopec.Graphics.Interface`
- Tests/Samples bauen darauf auf.

## Nicht aktive Bereiche

Diese Ordner gehören aktuell nicht zur Solution und sollen nicht ohne Klärung ausgebaut werden:

- `AvaloniaGetStarted.Desktop`
- `AvaloniaWebSockets`
- `TurtleCore`
- `TurtleCore.UnitTests`
- `Woopec.Wpf.Test`
