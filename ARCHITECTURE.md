# Architektur und Laufzeitverhalten

## Überblick
Ein ASP.NET-Core-Prozess stellt statische Browserdateien, Inhaltedaten und die Echtzeitverbindung bereit. Ein nur lokal aktivierter Editor verwendet gesonderte Endpunkte. Keine Build-Werkzeuge im ausgelieferten Server erforderlich.
Der Browser rendert mit Canvas 2D; Chat und Formulare sind normales HTML/CSS. Der Editor verwendet denselben Raumrenderer und dieselbe Koordinatenumrechnung.
Die Module unten sind Verantwortlichkeiten, keine Anweisung für je ein Projekt oder Interface.

## Verantwortlichkeiten
| Bereich | Aufgabe |
| --- | --- |
| Inhaltelader | YAML lesen, Schema und fachliche Referenzen prüfen, Laufzeitdaten liefern |
| Raumzustand | Teilnehmer, Ziele, Wege und bestätigte Bewegungen verwalten |
| Echtzeitadapter | Sitzungen und Nachrichten transportieren, Verbindungen bereinigen |
| Browserdarstellung | Bilder, Animationsframes, Namen, Sprechblasen und Interpolation |
| Raumeditor | Geometrie und Eigenschaften bearbeiten, prüfen, speichern und testen |

## Bewegung

Ticket 21 / Weltformat 1.8.0: `ObjectNavigation` kombiniert unveränderten Boden mit den ausdrücklich angegebenen aktuellen Zustandshindernissen und Ausgangssperren. `RoomSessionNavigation` prüft alle direkten Aktionswirkungen vor Übernahme anhand zum selben Zeitpunkt projizierter Figurenpositionen und lokaler Sicherheitsanker, einschließlich betroffener Übergangsziele. Erst nach Erfolg werden Zustand und nötige Wegkorrekturen gemeinsam bestätigt. Fehlgeschlagene Aktionen verändern keine Laufaufträge. Der Browser erhält wirksame Geometrie, Ausgänge und korrigierte Spielerwege in einem revidierten Raumereignis. Editorvorschau führt dieselben Regeln auf einer isolierten Raumdraft-/Weltkopie aus; keine zweite Browser-Wegfindung. Absolute Koordinaten, Toleranzen und Grenzen in CONTENT-FORMAT.md.
Vorgeschlagene MVP-Regel: logische Pixelkoordinaten im Hintergrundbild, Ursprung links oben, Fußpunkt als Figurenposition. Fenstergröße verändert keine Weltdaten.
Ein Raum besitzt einfache, nicht selbstschneidende begehbare Polygone. Hindernisse werden zunächst durch nicht begehbare Bereiche ausgespart; separate Kollisionsobjekte entfallen.
Der Client sendet ein Ziel. Der Server berechnet die aktuelle Position aus Weg und Zeit und ermittelt den neuen Weg mit 130 logischen Pixeln pro Sekunde. Eine vom Client mitgesendete Startposition und Fortschrittsmeldungen verändern die Serverposition nicht. Ein neuer gültiger Befehl ersetzt den alten Weg.
Außerhalb liegende oder unerreichbare Ziele werden für den MVP zurückgewiesen und sichtbar markiert; automatische Projektion auf den Rand ist später möglich.
Andere Figuren sind keine Hindernisse. Route und Geschwindigkeit bestimmt der Server. Für die erste Version reicht bestätigte Bewegung mit flüssiger Interpolation; clientseitige Vorhersage nur bei gemessenem Bedarf.
Vor Paket 02 Polygonregeln und Randtoleranzen präzisieren. Kein zweites abweichendes Wegfindungssystem im Browser schreiben.

## Synchronisierung
Beim Betreten liefert der Server einen vollständigen Snapshot mit Raum, Teilnehmern und laufenden Bewegungen. Danach folgen geordnete Änderungen mit Raumrevision bzw. Sequenz und Sitzungsbezug.
Raumwechsel verwenden die Ausgangs-ID; der Server löst das Ziel auf und akzeptiert den Wechsel innerhalb des Ausgangsradius zuzüglich fünf Pixeln Toleranz. Bewegungsereignisse tragen Raum-ID und eine laufende Bewegungsrevision.
Bewegungsberechnung hängt an verstrichener Zeit, nicht an Anzahl empfangener Pakete. Takt und Bandbreite erst messen; keine vorsorgliche Hochfrequenzsimulation.
Nach Wiederverbindung wird erneut ein Snapshot geladen. Vorgeschlagene MVP-Vereinfachung: abgebrochene Sitzung endet, erneuter Eintritt erzeugt genau eine neue Sitzung am gültigen Spawn. Fortsetzen alter Laufwege ist kein MVP-Ziel.
Ziel-, Raum- und Absenderdaten gelten nur nach serverseitiger Prüfung. Nachrichten aus veralteten Raumsitzungen dürfen keinen aktuellen Raum verändern.

## Chat
Nachrichten gelten nur für den aktuellen Raum. Sie sind auf 200 Zeichen und Namen auf 24 Zeichen begrenzt. Der Server vergibt Nachrichten-ID, Absender und Zeit und begrenzt den Versand auf fünf Nachrichten in drei Sekunden. Der Server hält die letzten 50 Nachrichten je Raum vor.

## Darstellung
Original-Pixelart ohne Glättung skalieren, Seitenverhältnis erhalten. Zeichenreihenfolge nach Fußpunkt-Y; echte Vordergrundmasken und perspektivische Skalierung später.
Mindestens eine mitgelieferte Platzhalterfigur mit Stand- und Laufzustand. Bilder pro Richtung können zunächst einfach sein; polierte Charaktergrafik ist kein Abnahmekriterium.
Mausklicks auf Chat und Editorbedienung dürfen keine Bewegung auslösen.

Ticket 18: `ui/game-viewport.ts` passt die gesamte Spieloberfläche (960 CSS-Pixel Basisbreite einschließlich Rahmen) mit einem gemeinsamen CSS-Transform an die verfügbare Breite und Höhe an. Ein ResizeObserver beobachtet Fensterfläche und unskalierte Oberflächengröße, damit auch Räume mit anderem Seitenverhältnis passen. Der Standard begrenzt den Faktor auf eins; der umschaltbare Button erlaubt zusätzliches Vergrößern. Chat, Aktionszeile und Spielbedienung skalieren mit. Der Renderer und die Umrechnung anhand des tatsächlichen Canvas-Rechtecks bleiben unverändert. Kein persistenter Modus, kein Betriebssystem-Vollbild und keine Änderung am Autorenformat.

## Editorzugriff
Editor nur in explizitem lokalen Autorenmodus und am Loopback-Interface. Öffentlicher Spielmodus enthält keine schreibbaren Editorendpunkte. Origin/Host prüfen und Schreibzugriffe gegen fremde Webseiten absichern.
Der Schalter `--authoring` aktiviert den Editor; ohne ihn antworten die Autoren-APIs mit 403 und die Editorseite mit 404. Host und Origin werden geprüft, Schreibzugriffe benötigen ein sitzungsgebundenes Antiforgery-Token. Uploads akzeptieren ausschließlich PNG mit geprüfter Signatur bis 10 MiB.
Dateizugriffe auf ein festgelegtes Projektverzeichnis beschränken; keine freien absoluten Pfade akzeptieren. PNG-Inhalte und Größenlimits prüfen. Diese Prüfungen gehören in den Editor-Slice, nicht in eine spätere Sicherheitsphase.
Speichern atomar; ungültige Daten überschreiben keine gültigen Dateien. Nicht gespeicherte Änderungen beim Wechsel melden.

## Build und Dependencies
TypeScript strict; erste Option tsc plus Browser-ES-Module, ein zusätzlicher Bundler nur wenn Paketauflösung/Produktionsausgabe ihn rechtfertigen. npm ist Build-Werkzeug, kein Anwendungsserver.
SignalR-Client ist vorgeschlagen; genauen Versionsbaum vor Aufnahme prüfen. YAML-Verarbeitung auf .NET-Seite, keinen Browser-YAML-Parser voraussetzen. YAML- und Schema-Pakete ebenso prüfen.
Keine eigene YAML-Implementierung aus Sicherheitsgründen bauen. Tests benötigen ebenfalls überprüfte Werkzeuge. Lockfiles umfassen Build- und Testabhängigkeiten.

## Client-Modulstruktur (TypeScript)

### Lokaler Ton im Spiel

Der Weltkatalog liefert zusätzlich die Inhaltsversion aus dem Manifest. `main.ts` wählt anhand von Welt-ID und Inhaltsversion den lokalen [Soundtrack](docs/audio.md). Nur das Spiel lädt die optionalen ChipCadence-Module dynamisch. Der Clientbuild bündelt die Musik getrennt von den Autorendateien der Welt. Die lokale Import Map und das unveränderte Modulverzeichnis halten die relative Worklet-Adresse gültig.

`GameAudio` übernimmt den letzten bestätigten Raum aus `RoomState.applySnapshot` einschließlich Führung und Wiederverbindung. Der Player bleibt über Raumwechsel erhalten. `ObjectActionFlow` meldet die Zielwirkung einer eigenen Aktion nur nach endgültiger Bestätigung. Beim Hinsetzen verbindet `PlayerInteractions` den eigenen Auftrag mit dem erstmaligen Eintreffen der gehaltenen Pose in einer neuen Raumrevision. Snapshots und fremde Aktionen lösen keine Geräusche aus. Audio belegt weder ein Hub-Kommando noch einen Serverzustand.

Die Simulation meldet pro Spielschritt, ob sich der eigene Fußpunkt tatsächlich bewegt hat. `WalkingSounds` wählt beim Auftritt das Material in Raumkoordinaten und führt den Sekundentakt der Uhr unabhängig von der Gehbewegung. Die Zuordnung liegt bei `referenceAudio`. `GameAudio` spielt alle Effekte im selben ChipCadence-Worklet ab. Für Schritte und Pendel begrenzt `playSfx` ab Version 0.3.0 den Ausklang auf 100 ms. Der Client berücksichtigt die zuletzt gemeldete Belegung der vier Plätze und zählt gleichzeitige Schritte und Uhrschläge gemeinsam. Der bei Benutzeraktivierung erzeugte Audiokontext dient auch der Erkennung von Unterbrechungen. Während einer Unterbrechung lösen Bewegungen keine Wiedergabe aus. Beim Verlassen schließt der Client Player und Kontext.

### Weitere Module
Der Browser-Client ist nach dem Single-Responsibility-Prinzip in saubere, entkoppelte Module gegliedert (siehe auch `docs/agents/coding-standards.md`):
- `types.ts` & `constants.ts`: Strikte Domänentypen, DTO-Verträge und Konfigurationskonstanten.
- `math.ts`: Reine Geometrie- und Vektorfunktionen (Polygon-Einschlusstests, Distanzen).
- `simulation/movement.ts` führt die Figuren von Wegpunkt zu Wegpunkt und steuert die Schrittfolge. Spiel und Editor verwenden dieselbe Simulation. Die Figur startet mit einem Schritt, behält beim Umlenken ihre Phase und wechselt beim Anhalten in Spalte 0 des Figurenbilds.
- `state/room-state.ts` verwaltet die lokalen und entfernten Spieler, ihre Zuordnung zum Figurenkatalog, die Objektzustände und den Chatverlauf.
- `network/room-client.ts`: SignalR-Verbindungslebenszyklus, Server-Invokes und HTTP-Fallback.
- `input/input-handler.ts` rechnet Mauspositionen in Raumkoordinaten um. Zeiger, Aktionszeile und Klick verwenden dieselbe Zielauswahl je Verb.
- `input/player-navigation.ts` behandelt Zielanfragen, Markierungen und die Annäherung an einen Ausgang bis zum Raumwechsel. Der Server entscheidet weiterhin über Wege und Übergänge.
- `input/player-interactions.ts` koordiniert Verbwahl, Annäherung, lokale Rückmeldungen und Abbruch. Die Abläufe für Objektaktionen und Gespräche bleiben in `ObjectActionFlow` und `NpcDialogueFlow`. Die Editorvorschau nutzt diese Abläufe mit eigenen Daten.
- `input/observation.ts` stellt den Text für „Ansehen“ aus dem aktuellen Raumzustand zusammen. Lesen löst weder Objektaktionen noch Chatnachrichten aus. Neue Rätsel wie die Kapitänstruhe werden mit den vorhandenen Zuständen, Verben und Dialogbedingungen in der Welt beschrieben.
- `ObjectActionFlow` gibt nach einer bestätigten Zustandsänderung den neuen Anzeigenamen an den Aufrufer zurück. Ausgenommen sind laufende Aufträge, Figurenanimationen und NPC-Reaktionen. `PlayerInteractions` zeigt ihn als lokale Beobachtung, wenn die Figur gerade keine Chatnachricht spricht. Ausgangssperren, Fernwirkungen und Gesprächsvarianten der Hafenpost stehen ausschließlich in den Raumdaten.
- `rendering/`:
  - `renderer.ts`: Master `RoomRenderer` als Kompositions-Schicht.
  - `character-renderer.ts`: Richtungsabhängiges Figuren- und Namensschild-Rendering.
  - `speech-bubble-renderer.ts`: Mehrzeilige Sprechblasen und Textumbruch.
  - `overlay-renderer.ts`: Debug-Geometrien, Klick-Ripples, Tür-Highlights und Verbindungsstatus.
  - `exit-signs.ts` zeichnet für jeden sichtbaren, freigegebenen Ausgang den Pfeil und bei Bedarf den Zielnamen. Es verarbeitet die Ausgangsliste des aktuellen Raums, die auch der Eingabe dient. Der Editor nutzt die Darstellung in der Spielvorschau.
  - `interaction-hints.ts` zeichnet die optionalen Zielmarkierungen an Gegenständen und Figuren. Es verwendet denselben Anker wie der Wegweiser, um offene Türen nur einmal zu kennzeichnen.
- `ui/chat-ui.ts`: XSS-sicheres Chat-Panel, Aktionszeile und DOM-Ereignisentkopplung.
- `game.ts`: `AdventureGame`-Fassade zur Orchestrierung aller Teilsysteme unter Wahrung stabiler E2E-Hooks.

## Geplante Erweiterung: Weltpakete und Darstellung

Ticket 10: Ein Laufzeitkatalog hält pro konfigurierter Welt eigene Raum- und Sitzungsdienste. Der Hub bindet die Verbindung beim Beitritt an deren Welt; Gruppen enthalten Welt- und Raum-ID. Explizites Verlassen bereinigt die Sitzung und Gruppen vor einer neuen Auswahl. Der Spielbrowser startet für einen Weltwechsel seine Seite neu; Reconnect tritt dagegen mit der gemerkten Welt-ID frisch am Startpunkt ein. Im Mehrweltbetrieb gibt es keine lokale HTTP-Ersatzbewegung bei Verbindungsverlust.

Autorenanfragen wählen mit `worldId` einen weltgebundenen Editordienst, der den Raumdienst der jeweiligen Spielsitzungen aktualisiert. Alle bisherigen Zugriffskontrollen gelten davor. Gespeicherte Ressourcenpfade bleiben relativ; HTTP-Raumdaten und Hub-Snapshots liefern weltbezogene Bildadressen. Die Bearbeitungsansicht und Vorschau lösen relative Bildpfade ausschließlich für die ausgewählte Welt auf.
Ticket 09 implementiert externe Weltpakete; Tickets 10–13 erweitern sie gemäß dem [Kompatibilitätsvertrag](docs/work-packages/world-format-compatibility.md). Welt-ID ist die vorgesehene Grenze für Räume, Ressourcen, Sitzungen und Chat. Ticket 09 betreibt eine ausgewählte Welt; Isolation gleichnamiger IDs im Mehrweltbetrieb folgt in Ticket 10. Laufender Zustand bleibt flüchtig. Optionale Draufsicht und feste Figurengröße, horizontale lokale Kamera und Tiefenskalierung behalten Raumkoordinaten und Fußpunkt als Grundlage. Ohne neue Angaben gilt bisheriges Verhalten; Kameraoffset ist lokal und kein Serverzustand. Konkrete Formate und Grenzen werden vor dem jeweiligen Paket bestätigt.

Ticket 11: Weltformat 1.1.0 trägt Perspektive, feste Figurenhöhe und separate Laufgeschwindigkeit. Der Server liefert die Angaben im Raum-Snapshot und bestimmt die Bewegung. Canvas-Renderer werden in Spiel und Editor geteilt; Editor-Vorschauwege nutzen dieselbe serverseitige Wegfindung mit ungespeicherten Raumdaten. Details und Kompatibilitätsmatrix in `docs/work-packages/world-format-compatibility.md`.

Ticket 12: `rendering/camera.ts` definiert den gemeinsamen Ausschnitt und die Bildschirm-/Raumumrechnung. Der lokale Renderer hält die horizontale Kamera, begrenzt sie am Raumrand und setzt sie beim Raumwechsel zurück. Die Raumebenen erhalten dieselbe Canvas-Translation, die Verbindungsanzeige folgt danach in Bildschirmkoordinaten. Eingabe und Tür-Hover lesen den aktuellen lokalen Offset. Der Editor hält eine eigene Bearbeitungsverschiebung; die Vorschau verwendet die Spielkamera. Das optionale Formatfeld `viewport` ist Konfiguration, kein gemeinsamer Kamerazustand.

Ticket 14: Weltpakete validieren den optionalen Figurenkatalog an der Inhaltsgrenze. `/api/worlds/{id}/characters` liefert ausschließlich validierte weltbezogene Bildadressen und Rasterdaten. `JoinRoom` akzeptiert eine Figuren-ID; der Hub löst Default und erlaubte IDs aus seiner Welt auf. Sitzung, Snapshots und Eintrittsereignisse führen dieselbe ID. Der Client löst sie mit dem vor Eintritt geladenen Katalog auf; der gemeinsame CharacterRenderer hält Bilder nach vollständiger Weltadresse und skaliert Quellframes zur Raumhöhe. Name und Figur stehen in der Weltwahl, der Editor verwendet den Default. Laufzeitbesitz und Weltisolation bleiben unverändert.

Ticket 15: RoomObjectValidation prüft optionale grafische Objekte getrennt von Raumgeometrie und Navigation. Das Format 1.4.0 erweitert die explizite Unterstützungsmatrix. RoomService bindet Objektbilder an die Weltadresse; HTTP und Hub liefern dieselben Objektdaten. ObjectRenderer zeichnet PNG-Alpha in Spiel und Editor; RoomRenderer mischt Objekte mit Figuren nach Tiefen-Y und zeichnet Namen/Sprechblasen anschließend. EditorObjects verwaltet Objektformular und vorhandene Uploadschnittstelle; der Canvas erlaubt Verschieben. Bearbeitung und eindeutige Auswahl verwaltet EditorState. Vertragsdetails in CONTENT-FORMAT.md.

## Bearbeitungszustand im Raumeditor (Ticket 17)
EditorState besitzt den bearbeiteten Raumentwurf, die Auswahl und den Ungespeichert-Status. Inspektor und Seitenformular lesen DOM-Eingaben; Objektverwaltung und Canvas reichen Bearbeitungen ebenfalls an das Zustandsmodul weiter. Die TypeScript-Raumansicht für lesende Aufrufer ist tief schreibgeschützt. Kleine Kernfunktionen bündeln Eigenschafts-, Koordinaten-, Objekt- und Entitätsregeln ohne DOM oder Netzwerk. Reine Auswahl und wirkungslose Eingaben erhöhen keine Bearbeitungsrevision; unverändert angezeigte optionale Defaults werden erhalten.

Ein Speichervorgang sendet eine Kopie mit Entwurfsidentität und Bearbeitungsrevision. Erfolg setzt nur genau diese noch aktuelle Revision auf sauber; neuere Bearbeitungen bleiben ungespeichert, Antworten für einen inzwischen anderen Entwurf verändern dessen Status nicht. Während des Speicherns ist weitere Bearbeitung möglich; die Speichern-Schaltfläche bleibt bis zum Abschluss gesperrt. Raumwahl und „Neu“ verlangen vor dem Verwerfen ungespeicherter Änderungen eine Bestätigung. Abbruch erhält Entwurf und Raumauswahl; verspätete Ladeantworten überschreiben keine inzwischen erfolgte Bearbeitung. Die Browserwarnung beim Verlassen verwendet denselben Änderungsstatus. Kein Undo/Redo und keine automatische Speicherung; keine Änderung des Autorenformats.

## Tiefenverlauf (Ticket 13)
RoomDepthScale wird vom versionierten Inhaltslader validiert, über HTTP und SignalR unverändert geliefert und im Editor erhalten. Die reine Funktion actorHeightAt im gemeinsamen Renderbereich berechnet die Zielhöhe anhand des lokalen, interpolierten Raumfußpunkts. Figurenrenderer, Namensschild und Sprechblasen verwenden dieselbe Höhe. Keine Änderung an Simulation, Wegfindung oder Kamera. Das Bildwerkzeug generate-depth-art.js erzeugt lokale Demo-PNGs mit Node-Standardmodulen; es ist keine Serverlaufzeit und benötigt keine neue Abhängigkeit.

## Geplante interaktive Raumobjekte (20–23, noch nicht implementiert)

[ADR 0002](docs/adr/0002-declarative-object-interactions.md) ergänzt die bisher rein grafischen Objekte: endliche deklarative Zustände, erlaubte Aktionen und direkte atomare Zielzustandszuweisungen innerhalb einer Welt. Der Server besitzt den flüchtigen Zustand, serialisiert konkurrierende Änderungen und liefert aktuelle Snapshots; Weltneustart setzt auf Anfangszustände zurück. Keine Scripts, VM, automatischen Aktionsketten oder zusätzliche Zustandspersistenz.

Ticket 21 ergänzt die bisher statischen Bodenregeln nur bei ausdrücklich neuen Formatangaben um zustandsabhängige Hindernisse und Ausgangssperren. Die alte Aussage „separate Kollisionsobjekte entfallen“ bleibt für die bisherigen Formate gültig. Resultierende Geometrie und laufende Wege müssen gemeinsam geprüft/aktualisiert werden; bei Überdecken/Einschließen einer Figur wird die gesamte Aktion abgewiesen. Eine endliche lokale Sicherheitsregel ist im Ticket vorgeschlagen und vor Umsetzung zu bestätigen. Darstellungsgröße bleibt unabhängig von Fußpunktnavigation.

Ticket 20: `RoomSessionManager` verwaltet je Weltinstanz Zustände und revisionsnummerierte Raumansichten unter derselben Sperre wie Sitzungen und Bewegung. Der Hub nimmt objekt- und aktionsbezogene Anfragen entgegen, bindet sie an die aktuelle Sitzung und verteilt vollständige Zustandsansichten betroffener Räume. Direkte Wirkungen werden gemeinsam geprüft und gesetzt. Die Raumrevision schützt vor veralteten Befehlen und verworfenen Ereignissen; eine spätere vollständige Raumansicht überholt eine ältere. Ein erfolgreiches Speichern in 1.6.0 setzt den Zustand synchron zurück und benachrichtigt die Weltteilnehmer. Der Client wendet bestätigte Zustände auf die gemeinsamen Objektzeichnungen an; die Editor-Vorschau zeigt den Anfangszustand. Zustandsabhängige Navigation und vollständige Editorbedienung folgen in 21 und 22.

Ticket 26 speichert den Anlaufauftrag, gehaltene Posen und ausstehende Gesten an der Serversitzung. Ankunft, Belegung, Abbruch und nachträgliche Wirkungen verwenden dieselbe Sperre wie Weg- und Objektzustandsänderungen. Der Server verteilt Figurenanimationen zusammen mit der aktuellen Raumansicht. Bewegungsrevisionen ordnen sie gegenüber Laufbefehlen. Der Hintergrunddienst und eingehende Raumkommandos verarbeiten fällige Ankünfte und Gesten in der zeitlichen Reihenfolge. Ausstehende Wirkungen durchlaufen die Objektaktions- und Navigationsprüfung erneut. Die Vorschau verwendet denselben Aktionspfad in einer isolierten Raumansicht und verwirft bei Bewegung eine lokal ausstehende Wirkung. Spiel und Vorschau zeichnen dieselben Sprite-Frames am Fußpunkt.

Ticket 30 hält die Führung in der jeweiligen Weltinstanz an der zustimmenden Sitzung. Der Hintergrunddienst steuert die Schritte. Der Gast stößt zum bestätigten Weg des NPCs und folgt mit konfigurierbarem Abstand. Der NPC läuft nach Ende allein über erreichbare Ausgänge zum Ausgangspunkt zurück. Inhaltsprüfung und Spiel verwenden dieselbe Rückwegsuche. Änderungen der Geometrie werden unter derselben Sperre geprüft wie die normale Bewegung. Geführte und manuelle Raumwechsel verwenden dieselbe Ausgangsprüfung und Gruppenaktualisierung. Der Chat prüft den erwarteten Raum und bindet Zustellung und Verlauf an dieselbe Raum-ID. Der Browser hält Ereignisse während des Gruppenwechsels bis zum neuen Raum-Snapshot zurück.

## Inventar ab Weltformat 1.17.0

Der Server leitet das gemeinsame Inventar unter derselben Sperre wie die Objektaktionen aus den aktiven Zuständen ab. Eine neue Raumrevision enthält bei einer Inventaränderung den ganzen Bestand für alle Räume der betreffenden Welt. Der Eintritt liefert denselben Bestand. Die Auswahl im Browser wird nach Gebrauch, Abbruch oder fremdem Verbrauch verworfen. Eine laufende Anfrage erhält weiterhin ihre eigene Bestätigung, auch wenn die Bestandsmeldung zuerst eintrifft. Intern liefert die Objektaktion die betroffenen Raum-IDs, die Revision und gegebenenfalls die Reaktion einer Figur. Der Sitzungsmanager erstellt daraus einmalig die vollständigen Zustandsmeldungen samt Bestand, Bewegungen und offenen Ausgängen. Die Vorschau verwendet die im Editor gehaltenen Objektzustände. [Entscheidung und Grenzen](docs/adr/0002-declarative-object-interactions.md#nachtrag-vom-22122026-zu-3536)

Bei einer Übergabe benennt die Aktion eine feststehende Figur im Raum. Der Server prüft die Entfernung zu ihrem Gesprächspunkt. Die normale Benutzung des Gegenstands am Objekt und die Übergabe an die Figur können denselben Zielzustand erreichen. Ein zurückgelegtes Werkzeug ist erneut am Fundort verfügbar.

Die Rechtecke für Bilddetails liefern Texte für Spiel und Vorschau. Ohne Erkenntnis entsteht die Antwort lokal. Es gibt dafür weder eine Objektaktion noch einen Eintrag in der Raumrevision.

## Erkenntnisse ab Weltformat 1.19.0

Für **Schau an** mit `discovery` ruft der Client `ExamineDetail` mit Raum und Erkenntnis-ID auf. Der Sitzungsmanager des Durchgangs prüft unter derselben Sperre wie beim Raumwechsel die Teilnahme, den aktuellen Raum und das dort definierte Ziel. Das Einfügen in die Menge der bekannten IDs entscheidet, ob die anfragende Person den Erst- oder Folgetext erhält. Die Antwort geht allein an diese Verbindung. Das Speichern eines Raums setzt die Erkenntnisse zusammen mit dem übrigen Spielfortschritt zurück. Die Editorvorschau führt pro Start eine eigene leere Menge.

Spiel und Editorvorschau lösen mit [targetsAt](src/AdventureChat.Client/src/input/interaction-hit.ts) aus einem sichtbaren Objektpixel, der Figurentiefe, den aktuellen Ausgängen und den Bilddetails die Ziele für ein Verb auf. Die Vorschau gibt ihre eigenen offenen Ausgänge mit. Das Spiel prüft Haupt- und Rechtsklick mit demselben Treffer je Mausposition. Das erhält bei beweglichen Objekten die Reihenfolge im Bild. Die Gesprächsfigur mit dem vordersten Fußpunkt lässt sich in einem Durchlauf bestimmen.

## Voraussetzungen ab Weltformat 1.20.0

Der Sitzungsmanager serialisiert Untersuchungen und Objektaktionen je Durchgang. Die bekannten Erkenntnisse liegen zusammen mit den Objektzuständen in `ObjectInteractionRuntime`. Die erste unerfüllte Gruppe beendet die Prüfung. Objektverweise lesen den aktuellen Zustand im Zielraum, Funde den daraus abgeleiteten Bestand. Bei zeitlich begrenzten Gesten prüft der Server die Voraussetzungen vor Beginn und beim Abschluss erneut. Damit berücksichtigt er auch Änderungen in einem anderen Raum, die keine neue Revision im eigenen Raum erfordern.

Erst nach Prüfung der direkten Wirkungen und der Navigation übernimmt die Laufzeit die neuen Zustände und die optionale Erkenntnis. Die Vorschau stellt ihre eigenen Erkenntnisse beim Aktionsaufruf in einem kurzlebigen Sitzungsmanager wieder her und ergänzt ihre Menge um das Ergebnis. Im Spiel akzeptiert der Server keine vom Client vorgegebene Liste bekannter Erkenntnisse.

## Solodurchgänge ab Weltformat 1.18.0

Jeder Solodurchgang erhält eine eigene Sitzungsverwaltung und einen festen Satz der zu Beginn gültigen Raumdefinitionen. Beim Speichern ersetzt der Editor Definitionen, ohne sie im laufenden Durchgang auszutauschen. Aktionen dürfen im Solospiel den Start-Spawn auch aus einem anderen Raum heraus nicht überdecken. Die SignalR-Zuordnung für direkte Nachrichten, Raumwechsel und zeitversetzte NPC- und Objektmeldungen bezieht den Durchgang ein. Der gemeinsame Einstieg nutzt unverändert die gemeinsame Laufzeit der Welt.

Der Server ordnet den Durchgang einer aktiven Verbindung zu. Nach Trennung benötigt ein neuer Beitritt zur selben Welt die Kennung und einen unabhängigen zufälligen Nachweis aus dem Sitzungsspeicher des Tabs. Ein zweiter aktiver Beitritt wird abgewiesen. Der Server verwirft getrennte Durchgänge nach 30 Minuten. Eine erfolgreiche Raumänderung im Editor verwirft die Solodurchgänge dieser Welt und meldet den Neustart. Vorschau und fehlgeschlagene Speicherungen ändern den Spielstand nicht.
