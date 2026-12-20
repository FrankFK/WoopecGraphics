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
- In `UsingAvaloniaProject/Properties/launchSettings.json` ist aktuell `--one_process` gesetzt. Damit läuft alles in einem Prozess, auch wenn ein Debugger attached ist. Für Einsteiger ist das später nicht das gewünschte Verhalten, aber zum Debuggen des Avalonia-Codes ist es einfacher.
