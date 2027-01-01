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
  Darum ist das hier anders gelöst: **Beim Debuggen werden zwei Prozesse gestartet**: Der eine Prozess durchläuft die Turtle Kommandos und übermittelt sie über einen Channel an den zweiten Prozess. Der zweite Prozess ist der UI-Prozess. Dieser nimmt die UI-Kommandos auf und zeigt sie an.

## 5 Building Block View

### 5.1 Gesamtsystem

Auf der obersten Ebene besteht das Programm des Benutzers aus dem individuellen Code des Benutzers, dem UI-agnostischen Core (`Woopec.Graphics`) und einem Frontend. Ziel-Frontend ist `Woopec.Graphics.Avalonia`; `Woopec.Wpf` ist die Legacy-Referenz:

![](Level1 (Klein).png)

Das Bild stammt noch aus der WPF-Ära; architektonisch soll das Frontend `Woopec.Wpf` durch Woopec.Graphics.Avalonia` ersetzt werden (in Arbeit), WPF bleibt erstmal noch als Referenz.

Erläuterungen:

| Block           | Erläuterung                                                  |
| --------------- | ------------------------------------------------------------ |
| Woopec.Graphics | Diese Library enthält die Klassen (z.B. `Turtle`) und Methoden (z.B. `Left`), die der User in seinem Code verwendet. Die Library erzeugt Änderungsbefehle für das UI, die über einen Channel an das Frontend weitergegeben werden. Informationen vom UI (z.B. im UI eingegebene Texte) werden aus einem zweiten Rückkanal gelesen. |
| Frontend        | Liest die Änderungsbefehle aus dem Channel und zeigt die Änderungen im UI an. Implementierung ist `Woopec.Graphics.Avalonia` (WIP). Im UI erfasste Informationen werden in einen Rückkanal geschrieben. |
| C# code of user | Der C#-Code des Users nutzt in seinem Main Window/der Main View ein UI-Control, in dem die Woopec-Objekte angezeigt werden. Der Code muss eine Methode mit Namen `WoopecMain` enthalten. In dieser Methode (und von ihr aufgerufenen Methoden) benutzt der Anwender die Klassen (z.B. `Turtle`) und Methoden (z.B. `Left`) von `Woopec.Graphics`, um die gewünschten Grafiken zu zeichnen. |
| Channels        | Im Debug-Modus laufen Woopec.Graphics und das Frontend in zwei separaten Prozessen. Die Channels dienen dAustausch der Daten zwischen `Woopec.Graphics` und dem Frontend. |

### 5.2 Level 2

Der Code besteht aus den folgenden Blöcken:

```mermaid
flowchart LR
  subgraph Woopec["Woopec"]
    Graphics["Woopec.Graphics"]
    Interface["Woopec.Graphics.Interface"]
    Internal["Woopec.Graphics.Internal"]
    Avalonia["Woopec.Graphics.Avalonia"]
  end
  Graphics --> Interface
  Internal --> Interface
  Avalonia --> Internal
  style Woopec fill:#dbeafe,stroke:#2563eb,stroke-width:2px
  classDef namespaceBox fill:#bfdbfe,stroke:#1d4ed8,color:#000
  class Graphics,Interface,Internal,Avalonia namespaceBox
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
flowchart LR
  subgraph Project["Woopec.Graphics"]
    Examples["Woopec.Graphics.Examples"]
    Graphics["Woopec.Graphics"]
    Helpers["Woopec.Graphics.Helpers"]
  end
  subgraph External["Woopec.Graphics.Interface"]
    Dtos["Woopec.Graphics.Interface.Dtos"]
    Screen["Woopec.Graphics.Interface.Screen"]
  end
  Examples --> Graphics
  Graphics --> Helpers
  Graphics -.-> Dtos
  Graphics -.-> Screen
  Helpers -.-> Dtos
  Helpers --> Graphics
  style Project fill:#dbeafe,stroke:#2563eb,stroke-width:2px
  style External fill:#f3f4f6,stroke:#6b7280,stroke-width:2px,stroke-dasharray:5 5
  classDef ownProject fill:#bfdbfe,stroke:#1d4ed8,color:#000
  classDef externalProject fill:#e5e7eb,stroke:#4b5563,color:#000,stroke-dasharray:5 5
  class Examples,Graphics,Helpers ownProject
  class Dtos,Screen externalProject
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
flowchart LR
  subgraph WI["Woopec.Graphics.Interface"]
    Dtos["Woopec.Graphics.Interface.Dtos"]
    Screen["Woopec.Graphics.Interface.Screen"]
  end
  Screen --> Dtos
  style WI fill:#dbeafe,stroke:#2563eb,stroke-width:2px
  classDef ownProject fill:#bfdbfe,stroke:#1d4ed8,color:#000
  class Dtos,Screen ownProject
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
flowchart LR
  subgraph WI["Woopec.Graphics.Interface"]
    Dtos["Woopec.Graphics.Interface.Dtos"]
    Screen["Woopec.Graphics.Interface.Screen"]
  end
  subgraph WInt["Woopec.Graphics.Internal"]
    Frontend["Woopec.Graphics.Internal.Frontend"]
    Communication["Woopec.Graphics.Internal.Communication"]
    Backend["Woopec.Graphics.Internal.Backend"]
  end
  Frontend -.-> Dtos
  Communication -.-> Screen
  Communication --> Backend
  Communication --> Frontend
  Communication -.-> Dtos
  Backend -.-> Dtos
  Backend -.-> Screen
  style WInt fill:#dbeafe,stroke:#2563eb,stroke-width:2px
  style WI fill:#f3f4f6,stroke:#6b7280,stroke-width:2px,stroke-dasharray:5 5
  classDef ownProject fill:#bfdbfe,stroke:#1d4ed8,color:#000
  classDef externalProject fill:#e5e7eb,stroke:#4b5563,color:#000,stroke-dasharray:5 5
  class Frontend,Communication,Backend ownProject
  class Dtos,Screen externalProject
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
flowchart LR
  subgraph WA["Woopec.Graphics.Avalonia"]
    Frontend["Frontend"]
    MainView["MainView"]
    WoopecGraphicsComponent["WoopecGraphicsComponent"]
    WoopecCanvas["Canvas (_canvasForWoopec)"]
    AvaloniaScreenObjectWriter["AvaloniaScreenObjectWriter"]
    CanvasLines["CanvasLines"]
  end
  subgraph WInt["Woopec.Graphics.Internal"]
    ScreenObjectConsumer["Graphics.Internal.Frontend.ScreenObjectConsumer"]
    IScreenObjectWriter["Graphics.Internal.Frontend.IScreenObjectWriter"]
    IScreenResultProducer["Graphics.Internal.Frontend.IScreenResultProducer"]
    Communication["Graphics.Internal.Communication"]
  end
  Frontend -->|creates MainWindow with| MainView
  MainView -->|contains| WoopecGraphicsComponent
  WoopecGraphicsComponent -->|contains| WoopecCanvas
  WoopecGraphicsComponent -->|creates and passes Canvas to| AvaloniaScreenObjectWriter
  AvaloniaScreenObjectWriter -->|adds/removes Avalonia-Line objects from CanvasLines to Children of| WoopecCanvas
  WoopecGraphicsComponent -.->|creates and calls StartProgram and ConsumeNextScreenObjectAsync| Communication
  WoopecGraphicsComponent -.->|ConsumeNextScreenObjectAsync calls HandleNextScreenObjectAsync| ScreenObjectConsumer
  AvaloniaScreenObjectWriter -.->|implements| IScreenObjectWriter
  AvaloniaScreenObjectWriter -->|contains| CanvasLines
  AvaloniaScreenObjectWriter -.->|AnimationTask completed, raises OnAnimationIsFinished, wired to AnimationOfGroupIsFinished| ScreenObjectConsumer
  AvaloniaScreenObjectWriter -.->|receives via SetScreenResultProducer| IScreenResultProducer
  style WA fill:#dbeafe,stroke:#2563eb,stroke-width:2px
  style WInt fill:#f3f4f6,stroke:#6b7280,stroke-width:2px,stroke-dasharray:5 5
  classDef ownProject fill:#bfdbfe,stroke:#1d4ed8,color:#000
  classDef externalProject fill:#e5e7eb,stroke:#4b5563,color:#000,stroke-dasharray:5 5
  class Frontend,MainView,WoopecGraphicsComponent,WoopecCanvas,AvaloniaScreenObjectWriter,CanvasLines ownProject
  class ScreenObjectConsumer,IScreenObjectWriter,IScreenResultProducer,Communication externalProject
```


Erläuterungen der obigen Objekte:

| Block                 | Erläuterung                                                  |
| --------------------- | ------------------------------------------------------------ |
| Frontend              | Einstiegspunkt `Frontend.Initialize(args)`. Konfiguriert die Avalonia-App (AppBuilder, FluentTheme, Dependency Injection) und erzeugt das MainWindow mit `MainView`. Titel und Fenstergröße kommen aus `Internal.Frontend.Configuration`. |
| MainView              | `ComponentBase` (Avalonia.Markup.Declarative). Enthält nur die `WoopecGraphicsComponent`. |
| WoopecGraphicsComponent | `ComponentBase`, der die eigentliche UI baut: ein Grid mit einem Avalonia `Canvas` (`_canvasForWoopec`). Erzeugt `AvaloniaScreenObjectWriter` und `Communication` und startet das Woopec-Programm. Sobald das Canvas sein Layout kennt (`LayoutUpdated`), startet die Consume-Loop: `ConsumeNextScreenObjectAsync()` wird per `Dispatcher.UIThread.Post` endlos weitergekettet. |
| WoopecCanvas           | `Avalonia.Controls.Canvas` (Feld `_canvasForWoopec`), das einzige Kind des Grid in `Build()`. `AvaloniaScreenObjectWriter` erhält ihn per Konstruktor und wendet die von `CanvasLines` gelieferten `CanvasChildrenChange`-Elemente auf `Canvas.Children` an. |
| AvaloniaScreenObjectWriter | Implementiert `IScreenObjectWriter`. Die Methoden `Update()` und `UpdateWithAnimation()` beherrschen aktuell nur `ScreenLine` - Objekte, die anderen kommen später. Bei `UpdateWithAnimation()` wird nach dem Einfügen des Elements `result.AnimationTask` awaited (`SignalAnimationFinishedAsync`) und danach das Event `OnAnimationIsFinished` ausgelöst — der `CommunicationBroker` hat es bereits mit `ScreenObjectConsumer.AnimationOfGroupIsFinished` verdrahtet. `SetScreenResultProducer()` speichert den Producer, es wird aber noch nichts zurückgesendet. |
| CanvasLines           | Eine Instanz dieser Klasse enthält die Woopec-Repräsentation aller Linien (Avalonia `Line`-Objekte), die im Frontend vorhanden sein sollen (Liste, adressiert über `ScreenLine.ID`). `Update(ScreenLine)` bildet Farbe (`ColorConverter`) und Punkte (`CanvasConverter`) ab und gibt eine `CanvasChildrenChange` zurück, die der Writer auf `Canvas.Children` anwendet. `UpdateWithAnimation(ScreenLine)` baut zusätzlich eine `Avalonia.Animation.Animation`, startet sie mit `RunAsync(line)` und liefert den resultierenden `Task` als `AnimationTask` in der `CanvasChildrenChange`. Der Task completed, wenn die Animation endet. |
| ScreenObjectConsumer  | (aus `Woopec.Graphics.Internal.Frontend`) Liest ScreenObjects aus dem Channel und ruft je nach `HasAnimations` `UpdateWithAnimation()` oder `Update()` am Writer auf. Objekte, die auf Animationen warten müssen, werden in `AnimationGroupsState` gepuffert, bis `AnimationOfGroupIsFinished()` sie freigibt. |
| IScreenObjectWriter   | Interface, das `AvaloniaScreenObjectWriter` implementiert (`Update`, `UpdateWithAnimation`, `SetScreenResultProducer`, Event `OnAnimationIsFinished`). |
| IScreenResultProducer | Interface, über das User-Input (z.B. Dialogantworten) an das Backend zurückfließt. In Avalonia zwar verdrahtet, aber noch ungenutzt. |
| Communication         | (aus `Woopec.Graphics.Internal.Communication`) `StartProgram()` startet den Woopec-Code im Ein- oder Zwei-Prozess-Modus (Debugging); `ConsumeNextScreenObjectAsync()` delegiert an den `ScreenObjectConsumer`. |

**Animations-Rückmeldung:** Wenn `UpdateWithAnimation()` eine animierte `ScreenLine` zeichnet, startet `CanvasLines` eine `Avalonia.Animation.Animation` per `RunAsync()` und liefert den Task als `AnimationTask` in der `CanvasChildrenChange`. `AvaloniaScreenObjectWriter` awaitet diesen Task (`SignalAnimationFinishedAsync`) und löst danach `OnAnimationIsFinished` aus. Dieses Event ist im `CommunicationBroker` fest mit `ScreenObjectConsumer.AnimationOfGroupIsFinished()` verdrahtet — der Consumer erfährt so, dass die Animation beendet ist, und kann Objekte freigeben, die auf sie gewartet haben.


**Noch nicht vorhanden (Vergleich mit der WPF-Referenz):**

- **Animationen (teilweise):** Animierte `ScreenLine`-Objekte (`turtle.forward`) werden jetzt gezeichnet: `CanvasLines.UpdateWithAnimation()` startet eine `Avalonia.Animation.Animation` per `RunAsync()` und `AvaloniaScreenObjectWriter` meldet das Ende über `OnAnimationIsFinished` → `AnimationOfGroupIsFinished()` zurück an den Consumer. Damit funktioniert auch die Queue-Logik (`AnimationGroupsState`, `WaitForCompletedMovementOf`). Noch offen: animierte `ScreenFigure` (`ScreenFigure`-Animationen werfen `NotImplementedException`), und falls eine Animation faulted, hängt der `RunAsync`-Task — die Queue würde dann blockieren (bisher nicht beobachtet).
- **Figuren:** Es gibt kein Äquivalent zu `CanvasPathes` — `ScreenFigure` (u.a. Füllungen und Turtle-Shapes) wird nicht unterstützt.
- **User-Input:** Keine Dialoge für `ScreenDialog`/`ScreenNumberDialog` (Äquivalente zu `TextInputWindow`/`NumberInputWindow`) und kein `ScreenTextBlock` (für `Screen.WriteText`, vgl. `TextBlockConverter`). Der `IScreenResultProducer` ist verdrahtet, aber es sendet noch nichts.
- **Diverses:** `WoopecGraphicsComponentDataService` ist nur ein DI-Beispiel/Platzhalter, `App.cs` ist faktisch leer.

##### 5.3.4.2 WPF (Legacy-Referenz)

`Woopec.Wpf` realisierte das UI mit Windows WPF. Der folgende Abschnitt bleibt als Referenz erhalten, wie das Frontend-Konzept ursprünglich funktionierte. Im folgenden Schaubild sind nur die wesentlichen Zusammenhänge visualisiert.

```mermaid
flowchart LR
  subgraph WW["Woopec.Wpf"]
    WoopecCanvas["WoopecCanvas.xaml.cs"]
    WpfScreenObjectWriter["WpfScreenObjectWriter"]
    CanvasLines["CanvasLines"]
  end
  subgraph WInt["Woopec.Graphics.Internal"]
    ScreenObjectConsumer["Graphics.Internal.Frontend.ScreenObjectConsumer"]
    IScreenObjectWriter["Graphics.Internal.Frontend.IScreenObjectWriter"]
    IScreenResultProducer["Graphics.Internal.Frontend.IScreenResultProducer"]
    Communication["Graphics.Internal.Communication"]
  end
  WoopecCanvas -.->|uses| Communication
  WoopecCanvas -->|uses| WpfScreenObjectWriter
  WoopecCanvas -.->|Call HandleNextScreenObjectAsync to care about next object| ScreenObjectConsumer
  WpfScreenObjectWriter -.->|implements| IScreenObjectWriter
  WpfScreenObjectWriter -.->|sends user input to| IScreenResultProducer
  WpfScreenObjectWriter -.->|OnAnimationFinished is set to AnimationOfGroupIsFinished| ScreenObjectConsumer
  CanvasLines -->|calls OnAnimationFinished when line is completed| WpfScreenObjectWriter
  WoopecCanvas -->|contains| CanvasLines
  style WW fill:#dbeafe,stroke:#2563eb,stroke-width:2px
  style WInt fill:#f3f4f6,stroke:#6b7280,stroke-width:2px,stroke-dasharray:5 5
  classDef ownProject fill:#bfdbfe,stroke:#1d4ed8,color:#000
  classDef externalProject fill:#e5e7eb,stroke:#4b5563,color:#000,stroke-dasharray:5 5
  class WoopecCanvas,WpfScreenObjectWriter,CanvasLines ownProject
  class ScreenObjectConsumer,IScreenObjectWriter,IScreenResultProducer,Communication externalProject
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

### 6.1 Ablauf: Eine Linie wird im Avalonia-Frontend angezeigt

```mermaid
sequenceDiagram
    actor UserCode as Woopec-Programm<br/>(Turtle/Pen, z.B. turtle.Forward)
    participant Backend as Woopec.Graphics.Internal.Backend<br/>(LowLevelScreen, ScreenObjectProducer)
    participant Channel as Channel
    participant Comm as Woopec.Graphics.Internal.Communication<br/>(Communication)
    participant FrontendInt as Woopec.Graphics.Internal.Frontend<br/>(ScreenObjectConsumer)
    participant Avalonia as Woopec.Graphics.Avalonia<br/>(WoopecGraphicsComponent, AvaloniaScreenObjectWriter,<br/>CanvasLines, Canvas)

    UserCode->>Backend: CreateLine() (für ID)
    UserCode->>Backend: DrawLine(ScreenLine-DTO)
    Backend->>Channel: TryWrite(ScreenLine)
    loop Consume-Loop auf dem UI-Thread
        Avalonia->>Comm: ConsumeNextScreenObjectAsync()
        Comm->>FrontendInt: HandleNextScreenObjectAsync()
        FrontendInt->>Channel: ReadAsync()
        Channel-->>FrontendInt: ScreenLine-DTO
        FrontendInt->>FrontendInt: ObjectIsWritable()? (AnimationGroupsState)
        FrontendInt->>Avalonia: Update(ScreenLine) bzw. UpdateWithAnimation()
        Avalonia->>Avalonia: CanvasLines.Update()/UpdateWithAnimation() → CanvasChildrenChange (ggf. mit AnimationTask)
        Avalonia->>Avalonia: UpdateCanvasChildren() → Canvas.Children.Add(Line)
        opt animiertes Objekt
            Avalonia->>Avalonia: await AnimationTask (RunAsync) → OnAnimationIsFinished
            Avalonia->>FrontendInt: AnimationOfGroupIsFinished() (via CommunicationBroker)
            FrontendInt->>FrontendInt: AnimationGroupsState gibt wartende Objekte frei
        end
    end
```

- Der Producer läuft auf einem eigenen Thread (`screenObjectProducingThread` in `Communication.StartProgram`); im Debug-Modus wird stattdessen ein zweiter Prozess gestartet und die Objekte laufen per Pipe durch den Channel (`ScreenObjectChannelWithinProcess` bzw. `ScreenObjectChannelInServerProcess`/`InClientProcess`).
- `ObjectIsWritable()` puffert Objekte, die auf laufende Animationen warten müssen, in `AnimationGroupsState`, bis `AnimationOfGroupIsFinished()` sie freigibt.
- Der Loop wird von `WoopecGraphicsComponent` per `Dispatcher.UIThread.Post` endlos weitergekettet; er startet, sobald das Canvas sein Layout kennt (`LayoutUpdated`).
- **Aktueller Stand Avalonia:** `Update()` und `UpdateWithAnimation()` behandeln `ScreenLine` (animiert per `Avalonia.Animation.Animation.RunAsync`, Abschluss signalisiert über `OnAnimationIsFinished`). `ScreenFigure`-Animationen, Dialoge und `ScreenTextBlock` sind noch nicht implementiert.

## 7 Deployment View

## 8 Crosscutting Concepts

## 9 Architectural Decisions

## 10 Quality Requirements

## 11 Risks & Technical Debt

## 12 Glossary





