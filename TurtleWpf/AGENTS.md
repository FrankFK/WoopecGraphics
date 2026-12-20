# AGENTS.md

## Status

`TurtleWpf` ist die **Legacy-/Referenz-Implementierung** des Woopec-Frontends mit WPF. Sie dokumentiert, wie das bisher funktioniert hat.

## Regeln

- Keine neuen Features in WPF einbauen.
- Neue UI-Features gehören in `../Woopec.Graphics.Avalonia`.
- Nurminimaler Paritäts-Bugfix erlaubt, wenn WPF-Referenzverhalten erhalten oder verglichen werden soll.
- Bei Änderungen notieren, welche Erkenntnis in Avalonia übernommen werden muss.

## Referenzpunkte

- `WoopecCanvas.xaml.cs`: Start/Initialisierung der Frontend-Kommunikation.
- `WpfScreenObjectWriter.cs`: `IScreenObjectWriter`-Implementierung und User-Input-Rückkanal.
- `CanvasLines.cs`: animierte Linien.
