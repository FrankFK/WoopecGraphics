# Interne Dokumentation

Interner Einstiegspunkt für die Entwicklung.

**Fokus:** Avalonia ist der primäre, aber noch unfertige Pfad. WPF ist Legacy/Referenz und zeigt, wie es bisher funktioniert hat.

## Lesen zuerst

- [Architecture.md](Architecture.md): aktuelle Core-Architektur und Frontend-Verträge. WPF-Abschnitte sind als Legacy-Referenz markiert; Avalonia ist das Ziel-Frontend (WIP).
- [003_AvaloniaMisc.md](003_AvaloniaMisc.md): aktueller Stand der Avalonia-Umstellung.
- [AktuelleArbeit.md](AktuelleArbeit.md): geplante Aufgaben, offene Entscheidungen und Done-Liste.

## Regeln

- Neue UI-Features gehören in `Woopec.Graphics.Avalonia`.
- WPF-Projekte (`TurtleWpf`, `UsingTurtleCanvas`, `UsingTurtleCore`, `UsingWoopec`, `TemplatePack`) nur als Referenz/Backup verwenden.
- `Woopec.Graphics`, `Woopec.Graphics.Interface` und `Woopec.Graphics.Internal` bleiben UI-agnostisch.

## Praktisch

- Avalonia kann über `UsingAvaloniaProject` getestet werden.
- `UsingAvaloniaProject/Properties/launchSettings.json` hat zwei Profile: `Debug (one process)` mit `--one_process` (alles in einem Prozess, nur für Debugging) und `User mode (two processes)` ohne Parameter (**Normalverhalten**: zweiter Prozess für die Ausgabe). Für Tests aus Nutzersicht immer das `User mode`-Profil wählen — Details in `../UsingAvaloniaProject/README.md`.
