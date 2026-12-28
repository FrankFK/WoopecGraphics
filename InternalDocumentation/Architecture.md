# Architecture

> **Geltungsbereich:** Die Core-Architektur (`Woopec.Graphics`, `Woopec.Graphics.Interface`, `Woopec.Graphics.Internal`) ist aktuell. WPF-Implementierungen sind Legacy-Referenz; das Ziel-Frontend ist `Woopec.Graphics.Avalonia` (Work in Progress). Details zum aktuellen Avalonia-Stand stehen in [003_AvaloniaMisc.md](003_AvaloniaMisc.md).

Solange das hier sowieso niemanden außer mir interessiert, kann ich hier auch alles auf Deutsch schreiben.

## 1 Introduction & Goals

C# ist eine großartige Programmiersprache. Eigentlich auch gut zu lernen und mit wenig Einstiegshürden. Allerdings nur solange man sich auf Consolen-Programme beschränkt. Aber wer will das schon, wenn sie/er eine Programmiersprache lernt. In anderen Sprachen ist das viel besser. In python kann man beispielsweise Turtle-Graphics nutzen und auch als Anfänger ganz leicht Programme mit Grafik programmieren. Das will ich auch für C# erreichen.

Diese Library soll absoluten Programmier-Anfänger ermöglichen, mit C# erste grafische Programme zu schreiben.

Daraus ergeben sich diese Haupt-Qualitätsziele:

* Die Befehle der Library müssen sehr leicht zu verstehen und zu benutzen sein.
* Debugging ist eine super Methode, um den geschriebenen Code nachzuvollziehen. Darum muss Debugging von Programmen, die man mit dieser Library geschrieben hat, leicht sein.
* Die Library soll auch noch für etwas fortschrittlichere Aufgaben nutzbar sein. Darum muss die Performance gut sein. Und es soll möglich sein, zeitlich parallel verschiedene Dinge auf dem Bildschirm zu animieren.

## 2 Constraints

Alles soll kostenlos nutzbar sein. Wichtig ist auch, dass ein Programmiereinsteiger auf seinem Rechner alle notwendigen Dinge schnell an den Start bringen kann. Logischerweise ist C# als Programmiersprache gesetzt. 

Eigentlich wäre es schön, wenn es geringe Systemvoraussetzungen für den Rechner des Anwenders gäbe. Man könnte beispielsweise fordern, dass ein funktionierender Browser ausreicht. Das war mir zu kompliziert und zu einschränkend. Darum gehe ich davon aus, dass der Anwender einen Rechner hat, auf dem er eine C# Entwicklungsumgebung einrichten kann. Ziel ist Plattformunabhängigkeit über Avalonia; die WPF-Referenz bleibt Windows-only.

## 3 Context & Scope

Der User programmiert ein C# Programm. In diesem C# Programm nutzt sie die Objekte der Woopec Library. Das Programm wird auf dem Bildschirm ausgeführt. Währenddessen kann der User sich das Programm ansehen und es auch gleichzeitig debuggen.

![image-20241109152507812](Context (Klein).png)



## 4 Solution Strategy

Die wesentlichen Lösungsideen:

* Die Befehle und Objekte orientieren sich stark an [Python Turtle Graphics](https://docs.python.org/3/library/turtle.html#module-turtle). Das ist für Anfänger gut geeignet.

* Es soll auch möglich sein, mehrere Objekte (Turtles) auf dem Bildschirm gleichzeitig zu animieren. Dafür wird das UI nicht selbst implementiert, sondern über ein Frontend abstrahiert. Historisch wurde dafür WPF benutzt; heute ist Avalonia das Ziel-Frontend und WPF bleibt als Referenz. Damit Kern und Frontend entkoppelt bleiben, kommunizieren sie über `Woopec.Graphics.Interface`/`Woopec.Graphics.Internal`.

* Einfaches Debuggen ist tricky:
  Der Programmieranfänger möchte eigentlich so etwas programmieren:

  ```csharp
  Turtle.Forward(50);
  Turtle.Left(90);
  Turtle.Forward(50);
  ```

  Dann möchte er mit dem Debugger durch diese Kommandos steppen und auf dem Bildschirm sehen, dass sich seine Turtle wie angegeben bewegt. 
  Der einfachste Implementierungsansatz wäre: Über ein UI-Event wird der obige Code aufgerufen, die Turtle-Befehle werden in UI-Befehle umgewandelt, und dann geht die Kontrolle wieder an das UI. Dieser Ansatz führt aber dazu, dass beim Debuggen obiger Zeilen auf dem UI *nichts passiert*, denn das UI hat noch nicht die Kontrolle zurück.
  Darum ist das hier anders gelöst: Beim Debuggen werden zwei Prozesse gestartet: Der eine Prozess durchläuft die Turtle Kommandos und übermittelt sie über einen Channel an den zweiten Prozess. Der zweite Prozess ist der UI-Prozess. Dieser nimmt die UI-Kommandos auf und zeigt sie an.

## 5 Building Block View

### 5.1 Gesamtsystem

Auf der obersten Ebene besteht das Programm des Benutzers aus dem individuellen Code des Benutzers, dem UI-agnostischen Core (`Woopec.Graphics`) und einem Frontend. Ziel-Frontend ist `Woopec.Graphics.Avalonia`; `Woopec.Wpf` ist die Legacy-Referenz:

![](Level1 (Klein).png)

Das Bild stammt noch aus der WPF-Ära; architektonisch soll das Frontend `Woopec.Wpf` durch Woopec.Graphics.Avalonia` ersetzt werden (in Arbeit), WPF bleibt erstmal noch als Referenz.

Erläuterungen:

| Block                     | Erläuterung                                                                                                                                                                                                 |
| ------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Woopec.Graphics           | Diese Library enthält die Klassen (z.B. `Turtle`) und Methoden (z.B. `Left`), die der User in seinem Code verwendet. Die Library erzeugt Änderungsbefehle für das UI, die über einen Channel an das Frontend weitergegeben werden. Informationen vom UI (z.B. im UI eingegebene Texte) werden aus einem zweiten Rückkanal gelesen. |
| Frontend                  | Liest die Änderungsbefehle aus dem Channel und zeigt die Änderungen im UI an. Implementierung ist `Woopec.Graphics.Avalonia` (WIP). Im UI erfasste Informationen werden in einen Rückkanal geschrieben. |
| C# code of user           | Der C#-Code des Users nutzt in seinem Main Window/der Main View ein UI-Control, in dem die Woopec-Objekte angezeigt werden. Der Code muss eine Methode mit Namen `WoopecMain` enthalten. In dieser Methode (und von ihr aufgerufenen Methoden) benutzt der Anwender die Klassen (z.B. `Turtle`) und Methoden (z.B. `Left`) von `Woopec.Graphics`, um die gewünschten Grafiken zu zeichnen. |
| Channels                  | Channels zum Austausch der Daten zwischen `Woopec.Graphics` und dem Frontend                                                                                                                                 |

### 5.2 Level 2

Der Code besteht aus den folgenden Blöcken:

```mermaid
---
  config:
    class:
      hideEmptyMembersBox: true
---
classDiagram
  direction LR
  class Woopec.Graphics
  class Woopec.Graphics.Interface
  class Woopec.Graphics.Internal
  class Woopec.Graphics.Avalonia
  Woopec.Graphics --> Woopec.Graphics.Interface
  Woopec.Graphics.Internal --> Woopec.Graphics.Interface
  Woopec.Graphics.Avalonia --> Woopec.Graphics.Internal
```

`Woopec.Graphics.Avalonia` ist das Frontend (WIP) und implementiert die Screen-Interfaces aus `Woopec.Graphics.Internal`.

Erläuterungen der Namespaces:

| Block                     | Erläuterung                                                  |
| ------------------------- | ------------------------------------------------------------ |
| Woopec.Graphics           | Dieser Namespace enthält die Klassen, die von Usern verwendet werden können (Turtle, Figure, Pen, etc.). Diese Klassen sind in der öffentlichen [Woopec Dokumentation](https://frank.woopec.net/woopec-docs-index.html) beschrieben |
| Woopec.Graphics.Interface | Enthält Data Transfer Objects (DTOs), die zwischen Woopec.Graphics und dem UI ausgetauscht werden, und ein Interface zu einem logischen Screen (LowLevelScreen) an den Woopec.Graphics diese DTOs schickt bzw. von dort empfängt.<br />Woopec.Graphics nutzt nur dieses Interface und ist so vom Rest entkoppelt |
| Woopec.Graphics.Internal  | Wie in Abschnitt 5.1 erläutert, tauscht Woopec.Graphics über Channels Informationen mit dem UI aus. Diese Logik ist hier implementiert. Hier werden auch alle Enden miteinander verknüpft. |
| Woopec.Graphics.Avalonia  | Frontend-Implementierung für Avalonia (WIP). Implementiert die Screen-Interfaces aus `Woopec.Graphics.Internal`. |



### 5.3 Level 3

#### 5.3.1 Woopec.Graphics

Das Projekt Woopec.Graphics enthält die Klassen, die ein externer User benutzt, und ein bisschen Hilfs-Code.

```mermaid
---
  config:
    class:
      hideEmptyMembersBox: true
---
classDiagram
  direction LR
  namespace Woopec.Graphics {
  class Graphics
  class Graphics.Examples
  class Graphics.Helpers
  }
  namespace Woopec.Graphics.Interface {
  class Graphics.Interface.Dtos
  class Graphics.Interface.Screen
  }
  Graphics.Examples --> Graphics
  Graphics --> Graphics.Helpers
  Graphics --> Graphics.Interface.Dtos
  Graphics --> Graphics.Interface.Screen
  Graphics.Helpers --> Graphics.Interface.Dtos
  Graphics.Helpers --> Graphics

```

Diese Namespaces gehören zum Projekt Woopec.Graphics:

| Namespace                | Erläuterung                                                  |
| ------------------------ | ------------------------------------------------------------ |
| Woopec.Graphics          | Dieser Namespace enthält die Klassen, die von Usern verwendet werden können (Turtle, Figure, Pen, etc.). Diese Klassen sind in der öffentlichen [Woopec Dokumentation](https://frank.woopec.net/woopec-docs-index.html) beschrieben |
| Woopec.Graphics.Examples | Beispielprogramme mit Woopec.Graphics                        |
| Woopec.Graphics.Helpers  | Einfache interne Hilfs-Objekte, die von Woopec.Graphics benutzt werden (alle `internal`) |

Die obigen drei Namespaces nutzen ausschließlich Code aus Woopec.Graphics.Interface und sind auf diese Weise vom Rest entkoppelt.

#### 5.3.2 Woopec.Graphics.Interface

Der Namespace Woopec.Graphics.Interface entkoppelt Woopec.Graphics vom Rest des Codes.

```mermaid
---
  config:
    class:
      hideEmptyMembersBox: true
---
classDiagram
  direction LR
  namespace Woopec.Graphics.Interface {
  class Graphics.Interface.Dtos
  class Graphics.Interface.Screen
  }
  Graphics.Interface.Screen --> Graphics.Interface.Dtos
```
Es gibt zwei Unter-Namespaces:

| Namespace                        | Erläuterung                                                  |
| -------------------------------- | ------------------------------------------------------------ |
| Woopec.Graphics.Interface.Dtos   | Data Transfer Objects, die im wesentlichen in Woopec.Graphics erzeugt werden und von dort an einen logischen Screen geschickt werden, dessen Interface in Graphics.Interface.Screen definiert ist. |
| Woopec.Graphics.Interface.Screen | Enthält das Interface zu einem logischen Screen, an den Woopec.Graphics Daten schickt, von dem Woopec.Graphics aber auch Daten empfängt (User-Input). |

Dieser Namenspace wird von allen anderen Namespaces genutzt. Alle anderen Namespaces nutzen die DTOs. Im Namespace Woopec.Graphics.Internal befinden sich Implementierungen der Interfaces aus Graphics.Interface.Screen.

#### 5.3.3 Woopec.Graphics.Internal

Der Namespace Woopec.Graphics.Internal bildet den Kern der Funktionalität ab.

Hier findet die Entkopplung von Backend und Frontend statt.

```mermaid
---
  config:
    class:
      hideEmptyMembersBox: true
---
classDiagram
  direction LR
  namespace Woopec.Graphics.Interface {
  class Graphics.Interface.Dtos
  class Graphics.Interface.Screen
  }
  namespace Woopec.Graphics.Internal {
  class Graphics.Internal.Frontend
  class Graphics.Internal.Communication
  class Graphics.Internal.Backend
  }
  Graphics.Internal.Frontend  --> Graphics.Interface.Dtos
  Graphics.Internal.Communication--> Graphics.Interface.Screen
  Graphics.Internal.Communication--> Graphics.Internal.Backend
  Graphics.Internal.Communication--> Graphics.Internal.Frontend
  Graphics.Internal.Communication--> Graphics.Interface.Dtos
  Graphics.Internal.Backend --> Graphics.Interface.Dtos
  Graphics.Internal.Backend --> Graphics.Interface.Screen

```


| Block                             | Erläuterung                                                  |
| --------------------------------- | ------------------------------------------------------------ |
| Woopec.Graphics.Internal.Backend  | Dies ist das Backend, das Woopec.Graphics-Befehle (wie `Turtle.Forward`) entgegennimmt und Ergebnisse (z.B. Tastatur-Input) an Woopec.Graphics zurückgibt. `LowLevelScreen` implementiert `ILowLevelScreen` aus `Woopec.Graphics.Interface.Screen`. Für die Verbindung zum Frontend stellt das Backend seine Channel-Enden (`ScreenObjectProducer`, `ScreenResultConsumer`) und die Channel-Interfaces für die Backend-Seite bereit; die konkrete Verkabelung übernimmt `Woopec.Graphics.Internal.Communication`. |
| Woopec.Graphics.Internal.Frontend | Dies ist der abstrakte Teil des Frontends. `ScreenObjectConsumer` liest DTOs aus dem Channel und gibt sie an `IScreenObjectWriter` weiter, das von konkreten Frontends implementiert wird (aktuell `Woopec.Graphics.Avalonia`). Über `IScreenResultProducer` können Frontends User-Input an das Backend liefern. Die Channel-Interfaces für die Frontend-Seite (`IScreenObjectChannelForReader`, `IScreenResultChannelForWriter`) liegen ebenfalls in diesem Namespace. |
| Woopec.Graphics.Internal.Communication | Hier werden Frontend und Backend miteinander verknüpft.      |


#### 5.3.4 Frontend-Implementierungen

Frontends implementieren die Screen-Interfaces aus `Woopec.Graphics.Internal`. Ziel-Frontend ist Avalonia; WPF ist die Legacy-Referenz.

##### 5.3.4.1 Avalonia (Ziel, WIP)

`Woopec.Graphics.Avalonia` realisiert das UI mit Avalonia (C#-Markup via Avalonia.Markup.Declarative, kein XAML). Es ist Work in Progress; aktuelle Experimente und offene Punkte stehen in [003_AvaloniaMisc.md](003_AvaloniaMisc.md). Wichtige Einstiegspunkte sind `Frontend.Initialize(args)`, `MainView` und `WoopecGraphicsComponent`. Im folgenden Schaubild sind nur die wesentlichen Zusammenhänge visualisiert.

```mermaid
---
  config:
    class:
      hideEmptyMembersBox: true
---
classDiagram
  direction LR
  namespace Woopec.Graphics.Avalonia {
  class Frontend {
    Initialize(args)
  }
  class MainView
  class WoopecGraphicsComponent {
    Build()
    DoNextTaskAndDispatchOvernextTask()
  }
  class AvaloniaScreenObjectWriter {
    Update()
    UpdateWithAnimation()
    SetScreenResultProducer()
    OnAnimationIsFinished
  }
  class ErrorWindow
  }
  namespace Woopec.Graphics.Avalonia.CanvasContent {
  class CanvasLines {
    Update(ScreenLine)
  }
  }
  namespace Woopec.Graphics.Internal {
  class Graphics.Internal.Frontend.ScreenObjectConsumer {
    HandleNextScreenObjectAsync()
  }
  class Graphics.Internal.Frontend.IScreenObjectWriter
  class Graphics.Internal.Frontend.IScreenResultProducer
  class Graphics.Internal.Communication
  }
  Frontend --> MainView : creates MainWindow with
  MainView --> WoopecGraphicsComponent : contains
  WoopecGraphicsComponent --> AvaloniaScreenObjectWriter : creates
  WoopecGraphicsComponent --> Graphics.Internal.Communication : creates and calls StartProgram and ConsumeNextScreenObjectAsync
  WoopecGraphicsComponent --> Graphics.Internal.Frontend.ScreenObjectConsumer : ConsumeNextScreenObjectAsync calls HandleNextScreenObjectAsync
  WoopecGraphicsComponent --> ErrorWindow : shows when task is faulted
  AvaloniaScreenObjectWriter --|> Graphics.Internal.Frontend.IScreenObjectWriter : implements
  AvaloniaScreenObjectWriter --> CanvasLines : uses for ScreenLine
  AvaloniaScreenObjectWriter --> Graphics.Internal.Frontend.IScreenResultProducer : receives via SetScreenResultProducer
```


Erläuterungen der obigen Objekte:

| Block                 | Erläuterung                                                  |
| --------------------- | ------------------------------------------------------------ |
| Frontend              | Einstiegspunkt `Frontend.Initialize(args)`. Konfiguriert die Avalonia-App (AppBuilder, FluentTheme, Dependency Injection) und erzeugt das MainWindow mit `MainView`. Titel und Fenstergröße kommen aus `Internal.Frontend.Configuration`. |
| MainView              | `ComponentBase` (Avalonia.Markup.Declarative). Enthält nur die `WoopecGraphicsComponent`. |
| WoopecGraphicsComponent | `ComponentBase`, der die eigentliche UI baut: ein Grid mit einem Avalonia `Canvas` (`_canvasForWoopec`). Erzeugt `AvaloniaScreenObjectWriter` und `Communication` und startet das Woopec-Programm. Sobald das Canvas sein Layout kennt (`LayoutUpdated`), startet die Consume-Loop: `ConsumeNextScreenObjectAsync()` wird per `Dispatcher.UIThread.Post` endlos weitergekettet. Schlägt ein Task fehl, wird ein `ErrorWindow`-Dialog gezeigt. |
| AvaloniaScreenObjectWriter | Implementiert `IScreenObjectWriter`. `Update()` beherrscht aktuell nur `ScreenLine` (über `CanvasLines`); `ScreenDialog`, `ScreenNumberDialog`, `ScreenTextBlock` und `ScreenFigure` werfen `NotImplementedException`. `UpdateWithAnimation()` ist noch nicht implementiert. `SetScreenResultProducer()` speichert den Producer, es wird aber noch nichts zurückgesendet. Das Event `OnAnimationIsFinished` ist deklariert, wird aber nie ausgelöst. |
| CanvasLines           | Verwaltet die Avalonia `Line`-Objekte des Canvas (Liste, adressiert über `ScreenLine.ID`). `Update(ScreenLine)` bildet Farbe (`ColorConverter`) und Punkte (`CanvasConverter`) ab und gibt eine `CanvasChildrenChange` zurück, die der Writer auf `Canvas.Children` anwendet. |
| ErrorWindow           | Einfache Fehlermeldung als modaler Dialog.                  |
| ScreenObjectConsumer  | (aus `Woopec.Graphics.Internal.Frontend`) Liest ScreenObjects aus dem Channel und ruft je nach `HasAnimations` `UpdateWithAnimation()` oder `Update()` am Writer auf. Objekte, die auf Animationen warten müssen, werden in `AnimationGroupsState` gepuffert, bis `AnimationOfGroupIsFinished()` sie freigibt. |
| IScreenObjectWriter   | Interface, das `AvaloniaScreenObjectWriter` implementiert (`Update`, `UpdateWithAnimation`, `SetScreenResultProducer`, Event `OnAnimationIsFinished`). |
| IScreenResultProducer | Interface, über das User-Input (z.B. Dialogantworten) an das Backend zurückfließt. In Avalonia zwar verdrahtet, aber noch ungenutzt. |
| Communication         | (aus `Woopec.Graphics.Internal.Communication`) `StartProgram()` startet den Woopec-Code im Ein- oder Zwei-Prozess-Modus (Debugging); `ConsumeNextScreenObjectAsync()` delegiert an den `ScreenObjectConsumer`. |


**Noch nicht vorhanden (Vergleich mit der WPF-Referenz):**

- **Animationen:** `UpdateWithAnimation()` ist nicht implementiert und `OnAnimationIsFinished` wird nie ausgelöst — die Verkabelung ist in `WoopecGraphicsComponent` sogar auskommentiert (TODO). ScreenObjects mit `HasAnimations` können daher nicht gezeichnet werden; es fehlen animierte Linien (`turtle.forward`), `WaitForCompletedMovementOf` und alles, was von der Animationsreihenfolge abhängt. Mögliche Ansätze (Keyframe-Animationen, `IsAnimated`-Polling, eigene Ease-Klasse) stehen in [003_AvaloniaMisc.md](003_AvaloniaMisc.md).
- **Figuren:** Es gibt kein Äquivalent zu `CanvasPathes` — `ScreenFigure` (u.a. Füllungen und Turtle-Shapes) wird nicht unterstützt.
- **User-Input:** Keine Dialoge für `ScreenDialog`/`ScreenNumberDialog` (Äquivalente zu `TextInputWindow`/`NumberInputWindow`) und kein `ScreenTextBlock` (für `Screen.WriteText`, vgl. `TextBlockConverter`). Der `IScreenResultProducer` ist verdrahtet, aber es sendet noch nichts.
- **Diverses:** `WoopecGraphicsComponentDataService` ist nur ein DI-Beispiel/Platzhalter, `App.cs` ist faktisch leer.

##### 5.3.4.2 WPF (Legacy-Referenz)

`Woopec.Wpf` realisierte das UI mit Windows WPF. Der folgende Abschnitt bleibt als Referenz erhalten, wie das Frontend-Konzept ursprünglich funktionierte. Im folgenden Schaubild sind nur die wesentlichen Zusammenhänge visualisiert.

```mermaid
---
  config:
    class:
      hideEmptyMembersBox: true
---
classDiagram
  direction LR
  namespace Woopec.Wpf {
  class WoopecCanvas.xaml.cs
  class WpfScreenObjectWriter {
    delegate OnAnimationFinished
    Update()
    UpdateWithAnimation()
  }
  class CanvasLines
  }
  namespace Woopec.Graphics.Internal {
  class Graphics.Internal.Frontend.ScreenObjectConsumer {
    HandleNextScreenObjectAsync()
    AnimationOfGroupIsFinished()
  }
  class Graphics.Internal.Frontend.IScreenObjectWriter
  class Graphics.Internal.Frontend.IScreenResultProducer
  class Graphics.Internal.Communication
  }
  WoopecCanvas.xaml.cs --> Graphics.Internal.Communication : uses
  WoopecCanvas.xaml.cs --> WpfScreenObjectWriter : uses
  WoopecCanvas.xaml.cs --> Graphics.Internal.Frontend.ScreenObjectConsumer : Call HandleNextScreenObjectAsync to care about next object
  WpfScreenObjectWriter --|> Graphics.Internal.Frontend.IScreenObjectWriter : implements
  WpfScreenObjectWriter --> Graphics.Internal.Frontend.IScreenResultProducer : sends user input to
  WpfScreenObjectWriter -- Graphics.Internal.Frontend.ScreenObjectConsumer : OnAnimationFinished is set to AnimationOfGroupIsFinished
  CanvasLines --> WpfScreenObjectWriter : calls OnAnimationFinished when line is completed
  WoopecCanvas.xaml.cs --> CanvasLines : contains
```


Erläuterungen der obigen Objekte:

| Block                 | Erläuterung                                                  |
| --------------------- | ------------------------------------------------------------ |
| WoopecCanvas.xaml.cs  | WPF Canvas, der die Grafiken anzeigt. Zu Beginn wird Code aus Graphics.Internal.Communication aufgerufen, um alles richtig zu initiieren. Der Code hinter diesem Canvas triggert über Aufruf von HandleNextScreenObjectAsync() das Lesen weiterer Objekte aus dem Channel. |
| WpfScreenObjektWriter | Sorgt dafür, dass die Objekte im Canvas gezeichnet werden. Implementiert einen IScreenObjectWriter, der von einem ScreenObjectConsumer mit neuen Objekten versorgt wird (über Aufruf von `Update()` oder `UpdateWithAnimation()`, oben nicht eingezeichnet) |
| CanvasLines           | Eine Linie, die ggf. animiert im Canvas gezeichnet wird. Diese Linien werden (nicht eingezeichnet) vom WpfScreenObjectWriter erzeugt. Eine Linie kann animiert sein, d.h. sie wird auf dem Bildschirm animiert. Wenn die Animation beendet ist, wird diese Information an das Delegate `OnAnimationFinished` des WpfScreenObjectWriters weitergegeben. Dieses Delegate ist auf die Methode `AnimationOfGroupIsFinished()` des ScreenObjectConsumers gesetzt. Auf diesem Weg erhält der Consumer, dass eine Animation beendet wurde. Er kann dann prüfen, ob es Objekte gibt, die auf die Beendigung dieser Animation gewartet haben. Diese Objekte können dann gezeichnet werden. |
|                       |                                                              |
|                       |                                                              |

## 6 Runtime View

## 7 Deployment View

## 8 Crosscutting Concepts

## 9 Architectural Decisions

## 10 Quality Requirements

## 11 Risks & Technical Debt

## 12 Glossary





