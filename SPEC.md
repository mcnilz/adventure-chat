# Spezifikation – begehbarer Adventure-Chat
MVP abgenommen. Der tatsächliche Umsetzungsstand steht in active-state.md. Tickets 20–23 behandeln interaktive Raumobjekte. Tickets 24–33 behandeln Figureninteraktionen und NPCs.

## Freigegebene Erweiterung für Musik und Geräusche

[Ticket 39](.scratch/adventure-chat/issues/39-chipcadence.md) ergänzt im Spiel eine freiwillig aktivierte lokale Tonspur. Ein gemeinsames Stück mit sieben Raumvarianten begleitet die Referenzwelt. Bestätigte eigene Handlungen lösen Geräusche und kurze musikalische Einschübe aus. Musik und Effekte haben getrennte gespeicherte Einstellungen. Verbindungswiederherstellung, fremde Aktionen und Audioausfälle dürfen den Spielablauf nicht beeinträchtigen. Es gibt keine Sprachübertragung und keinen Musikeditor.

Eigene Schritte klingen je nach Untergrund am aktuellen Fußpunkt unterschiedlich. Der Klang kann auch innerhalb eines Raums wechseln, etwa vom Pflaster auf das Gras am Waldweg. Die Pendeluhr der Lounge tickt nur aus der Nähe. Schritte und Uhr bleiben leise und folgen den Soundeffekt-Einstellungen. Fremde Figuren und NPCs lösen keine Schritte aus. Die Zuordnung gehört zum Soundtrack der Referenzwelt.

## Problem Statement
Ein gewöhnliches Chatfenster vermittelt keinen gemeinsamen Ort. Der Benutzer möchte sich mit anderen Personen in einer Welt im Stil klassischer Lucasfilm-Adventures treffen, mit Figuren bewegen und schreiben können.

## Solution
Ein Browser zeigt einen zweidimensionalen Raum mit Hintergrundbild und animierten Figuren. Ein Klick bewegt die eigene Figur innerhalb begehbarer Flächen. Andere Teilnehmer sehen diese Bewegung. Ein Raumchat mit dauerhaft sichtbarem Verlauf innerhalb der Sitzung und kurzlebigen Sprechblasen unterstützt Gespräche. Türen verbinden Räume. Ein lokaler Browsereditor erzeugt die Raumdaten.

## User Stories
1. Als Besucher möchte ich mit einem Anzeigenamen eintreten, damit andere mich erkennen.
2. Als Besucher möchte ich meine Figur eindeutig erkennen.
3. Als Besucher möchte ich durch Klicken ein Ziel setzen.
4. Als Besucher möchte ich Hindernisse umgehen, damit die Figur im begehbaren Bereich bleibt.
5. Als Besucher möchte ich während des Laufens ein neues Ziel wählen.
6. Als Besucher möchte ich andere Teilnehmer und deren Namen sehen.
7. Als Besucher möchte ich Raumnachrichten schreiben und lesen.
8. Als Besucher möchte ich erkennen, welche Figur etwas sagt.
9. Als Besucher möchte ich eine Tür benutzen und im Zielraum erscheinen.
10. Als Besucher möchte ich Verbindungsverlust erkennen und anschließend einen konsistenten Raum sehen.
11. Als Autor möchte ich ein PNG-Hintergrundbild importieren.
12. Als Autor möchte ich begehbare Flächen mit der Maus zeichnen und ändern.
13. Als Autor möchte ich Startpunkte und Raumübergänge platzieren.
14. Als Autor möchte ich Änderungen speichern und nach Neustart wieder öffnen.
15. Als Autor möchte ich einen Raum direkt ausprobieren.
16. Als Autor möchte ich Raumdateien lesbar bearbeiten und mit Schema-Unterstützung prüfen.
17. Als Entwickler möchte ich mit dokumentierten lokalen Befehlen bauen und testen können.

## Implementation Decisions
Verbindliche Richtung: TypeScript, .NET-Backend, Browsereditor, YAML-Authoring, einfache PNG-Ressourcen, minimale Abhängigkeiten. SCUMM dient als konzeptionelles Vorbild.
Vorgeschlagen: Canvas 2D und SignalR, ein Serverprozess, lokales Dateisystem für Inhalte, keine Datenbank.
Stabile Raum-, Spawn-, Ausgangs- und Sitzungs-IDs sowie Trennung von Raumdefinition und Laufzeitstatus gehören bereits in den MVP. Keine gemeinsame C#-/TypeScript-Domänenbibliothek erzwingen.

## Testing Decisions
Beobachtbares Verhalten statt interner Methoden prüfen. TESTING.md schlägt drei öffentliche Grenzen vor, die vor Umsetzung des betreffenden Pakets bestätigt werden müssen. Bestehende Tests und tatsächliche Nachweise stehen in den Tickets und active-state.md.

## MVP-Abnahme
- [ ] Autor erstellt zwei Räume im Editor, speichert und öffnet sie nach Neustart.
- [ ] Zwei voneinander unabhängige Browserkontexte betreten denselben Raum.
- [ ] Eigene und fremde Figuren sind unterscheidbar; Bewegung ist sichtbar animiert.
- [ ] Wegfindung bleibt in erlaubten Flächen; unerreichbare Ziele teleportieren niemanden.
- [ ] Beide Teilnehmer sehen Raumnachrichten im Verlauf und kurz als Sprechblase.
- [ ] Raumwechsel aktualisiert Teilnehmerlisten und Nachrichtenempfänger korrekt.
- [ ] Verbindungsverlust wird angezeigt; Wiederverbindung erzeugt keine verwaisten Doppelgänger.
- [ ] Client kann keine Positionen, Absender oder fremden Raumzugehörigkeiten erzwingen.
- [ ] Projekt lässt sich lokal mit dokumentierten Voraussetzungen starten.
- [ ] Keine Node-Laufzeit auf dem Anwendungsserver erforderlich.

## Out of Scope des ursprünglichen MVP
Inventar, Gegenstandsaktionen, Dialogbäume, Skriptsprache, SCUMM-Dateiformate, Charaktereditor, Audio-/Videochat, öffentliche Registrierung, öffentliche Moderationsoberfläche, mobile Optimierung, Datenbank, persistente Chatarchive, verteilte Server, Hosting und GitHub-Veröffentlichung. Die späteren Erweiterungen legen ihren jeweiligen Umfang separat fest.

## Further Notes
Vorläufige Testzielgröße: zehn gleichzeitige Teilnehmer. Private Testumgebung ist keine Freigabe für öffentlichen Betrieb. Für öffentliche Nutzung später Zugang, Moderation, Datenschutz und Missbrauchsschutz konkret planen.

## Erweiterung: Weltpakete und Darstellung
Externe Weltpakete werden unabhängig von der Anwendung betrieben; eine mitgelieferte Referenzwelt demonstriert den Ablauf. Die Weltwahl und die Trennung von Teilnehmern, Ressourcen und Raumchat zwischen Welten folgen in Ticket 10. Laufender Zustand wird nicht persistiert. Tickets 11–13 ergänzen begehbare Draufsichtkarten, horizontales Scrollen und kontinuierliche Tiefenskalierung. Mitgelieferte Demo-Welten zeigen drei erreichbare Szenarien: Scrollen, Tiefe und die Kombination; mindestens ein scrollender Raum ist eine Karte. Details und Abnahme stehen in den Tickets 09–13.

## Bestätigte Erweiterung: interaktive Raumobjekte (20–23)

Planungsauftrag vom 10.11.2026 aus dem Sprachgespräch: „Ich will das Projekt weiter planen. Ich möchte jetzt neue Features und dazu die Tasks“, nach Konkretisierung „Das passt erstmal so leg das mal an“. Bestätigt sind der folgende Funktionsumfang und dessen Ticketplanung, keine Implementierung und keine Abnahme bestehender Pakete. Tickets 18/19 bleiben ready-for-human.

Nachtrag 12.11.2026: Paket 20 und seine Detailentscheidungen/Testgrenzen wurden separat bestätigt; Implementierungs- und Abnahmestand stehen im Ticket. Die Freigabe umfasst keine Abnahme von 18 oder 19 und keine Implementierung der folgenden Pakete.

Weiterer Nachtrag 12.11.2026: Paket 21 einschließlich lokaler Fußpunkt-/Sicherheitsankerregel, Ablehnung gesperrter vorgesehener Spawns, Neuberechnung beziehungsweise sicherem Stopp und öffentlicher Testgrenzen separat mit „ja“ bestätigt. Eigenes Navigationsformat 1.8.0 nach dem bereits veröffentlichten 1.7.0 für mehrere Bedienpunkte; ältere Bündel bleiben unverändert. Die Freigabe umfasst keine Abnahme von 18/19 und keine Implementierung von 22/23. Maßgeblich sind der konkretisierte Vertrag in CONTENT-FORMAT.md und der tatsächliche Prüf-/Abnahmestand im Ticket 21.

Als Spieler möchte ich Raumobjekte gemeinsam mit anderen verändern und deren Änderungen mit einer erlaubten Gegenaktion rückgängig machen. Autorendaten definieren endliche Anfangszustände, zulässige Aktionen und direkte Auswirkungen; keine Skriptsprache oder VM. Alle Spieler derselben Welt erhalten denselben serverautoritativen Zustand, auch bei späterem Eintritt. Gleichzeitige Aktionen haben eine eindeutige serverseitige Reihenfolge. Der Zustand bleibt bis zum Neustart der Welt erhalten; Neustart auf Anfangszustände ist ausdrücklich akzeptiert, zusätzliche Zustandspersistenz nicht erforderlich.

Zum Einstieg gehören Öffnen/Schließen und Ziehen/Drücken. Ein Stuhl hat genau zwei konfigurierte Positionen „am Tisch“ und „zurückgeschoben“. Direkte ausdrücklich konfigurierte Verknüpfungen erlauben etwa, dass eine Schalteraktion den Schalter und ein anderes Objekt wie ein Tor zusammen und konsistent ändert. Keine automatischen Ereignisketten, freie Möbelphysik, Inventargegenstände, Aufheben oder Dialoge.

Hindernisflächen und Ausgangssperren folgen dem Zustand: Der Stuhl kann ständig blockieren und seine Fläche mitbewegen, die offene Tür gibt den Durchgang frei. Wegfindung berücksichtigt Änderungen einschließlich laufender Routen. Bestätigte konservative Richtung: Eine Änderung verständlich ablehnen, wenn sie eine Figur überdeckt oder einschließt. Die endliche technische Definition, Randtoleranzen und Testgrenzen werden vor Ticket 21 bestätigt; dessen lokaler Sicherheitsanker-Vorschlag ist keine Zusage globaler Rätsellösbarkeit.

Eine klassische LucasArts-artige Verbenleiste mit Vorbild links unten ergänzt die bestehende Aktions-/Statuszeile. Verb und Objekt bilden einen Satz, beispielsweise „Öffne Tür“. Autoren konfigurieren Zustände, Aktionen, direkte Objektverknüpfungen und Hindernisse im Browsereditor; die gemeinsame Vorschau verwendet dieselben Regeln und dieselbe Darstellung. Eine Handvoll nutzbarer Referenzobjekte demonstriert Tür, Stuhl und Schalter mit verbundenem Tor.

Jeder Objektklick führt mit dem ausgewählten Verb direkt höchstens eine Aktion aus. Am zurückgeschobenen Werkstattstuhl löst „Benutzen“ das Hinsetzen aus.

Die abnehmbaren Pakete und ihre noch zu bestätigenden Detailentscheidungen/Testgrenzen sind:

1. [20: Gemeinsame Zustände, Aktionen und direkte Verknüpfungen](.scratch/adventure-chat/issues/20-shared-object-actions.md).
2. [21: Zustandsabhängige Hindernisse und sichere Durchgänge](.scratch/adventure-chat/issues/21-state-dependent-navigation.md).
3. [22: Verbenbedienung und Browsereditor](.scratch/adventure-chat/issues/22-verbs-and-interaction-editor.md).
4. [23: Interaktive Referenzbeispiele](.scratch/adventure-chat/issues/23-interactive-reference-examples.md).

Ticket 20 veröffentlichte die optionalen Minor-Erweiterungen 1.6.0 für Objektaktionen und 1.7.0 für mehrere Bedienpunkte. Ticket 21 veröffentlichte 1.8.0 für zustandsabhängige Navigation. Alte grafische Objekte bleiben ohne neue Angaben rein grafisch und alte Navigation behält ihr Verhalten. Veröffentlichte Schemas einschließlich Teilschemas sowie ältere Referenzfixtures bleiben unverändert. Server akzeptieren nur ausdrücklich unterstützte Versionen. Details stehen in [ADR 0002](docs/adr/0002-declarative-object-interactions.md) und im [Kompatibilitätsvertrag](docs/work-packages/world-format-compatibility.md).

Dieser Planungsauftrag verändert keine Produktdateien, Weltinhalte oder Bilder, führt keine neuen Abhängigkeiten ein und autorisiert keine Bilderzeugung, Serveränderung oder Implementierungscommits. Umsetzung erst nach separater Freigabe des jeweiligen Pakets gemäß PLAN.md.

## Beispiele in der Referenzwelt

Zu jeder neuen Funktion gehört im selben Paket ein konkretes, vom normalen Einstieg aus gut auffindbares Beispiel in der Referenzwelt. Beispiele werden nach Möglichkeit in vorhandene Räume integriert und über kurze Wege erreichbar gemacht. Wenn eigene Räume sinnvoll sind, kann ein zentraler Startraum direkte Zugänge anbieten. Die konkrete Platzierung hängt von der Funktion ab. Die [Abnahmeregeln](PLAN.md#beispiele-in-der-referenzwelt) stehen im Umsetzungsplan.

## Erweiterung: Figureninteraktionen und NPCs (24–33)

Autoren können Objektaktionen sichtbare Übergänge zwischen definierten Zuständen zuordnen. Sie können außerdem je Objektaktion einen Bedienpunkt, eine Blickrichtung und eine gehaltene Figurenpose oder eine kurze Animation festlegen. Die Zuordnung lässt sich an verschiedenen Objekten und für verschiedene Handlungen einsetzen. Eine sichtbare Objektwirkung kann auf die kurze Animation folgen.

Mit „Spreche mit“ öffne ich bei einem NPC vorbereitete Gesprächsoptionen. Vorhandene Objektzustände können verfügbare Fragen oder Antworten im Verlauf ändern. Ein NPC kann im Raum einen vorgegebenen Weg ablaufen. Ein konfigurierbarer Aufenthaltsbereich mit wechselnden Zielen ist eine optionale Vertiefung.

Ein NPC kann eine Führung anbieten. Nach Zustimmung folgt ihm die Figur des Besuchers über mehrere Räume und der Besucher erhält an Stationen Erläuterungen. Er kann jederzeit wieder selbst steuern. Als optionale Vertiefung können Autoren einer gezielten Objektaktion eine Reaktion eines NPC zuordnen, etwa das Ansteuern eines konfigurierten Ziels.

Solange die Sprechblase einer Spielerfigur oder eines NPCs sichtbar ist, bewegen sich bei sichtbarem Gesicht die Lippen. NPCs können eine Äußerung mit einer kurzen Geste begleiten, etwa einer Handbewegung. Bei privaten Dialogen bleiben auch die zugehörigen Animationen auf die Gesprächsansicht beschränkt. Die Referenzwelt erhält eine eigene NPC-Grafik im Stil des Design Guides, die sich von den auswählbaren Spielerfiguren unterscheidet.

Ein mögliches Gesamtbeispiel ist eine kurze Büroeinführung. Eine Klingel verändert das Empfangsgespräch und kann bei Umsetzung der optionalen Reaktion einen NPC zum Eingang rufen. Beim Rundgang fährt ein Schreibtisch per Taste zwischen zwei Höhen. Ein Sitzplatz und eine Tafel zeigen eine gehaltene Pose und eine kurze Geste mit sichtbarem Ergebnis.

Der [Epic-Entwurf](.scratch/adventure-chat/issues/24-interactive-worlds-epic.md) und [PLAN](PLAN.md) verlinken die abnehmbaren Pakete, offenen Entscheidungen und vorgeschlagenen öffentlichen Testgrenzen. Die Erweiterung baut auf vorhandenen Objektzuständen, Verben und geprüften Laufwegen auf. Der Vertrag für direkte Objektaktionen steht in [ADR 0002](docs/adr/0002-declarative-object-interactions.md). Neue optionale Autorenangaben erfordern die Prüfung von SemVer und älteren unveränderten Referenzfixtures. Die Pakete 25–33 enthalten weder Inventar noch eine allgemeine Skriptsprache. Die Tickets dokumentieren Vorschläge zur Planung. Jedes Umsetzungspaket benötigt seine eigene Freigabe.

## Gemeinsames Inventar und Nachtregatta (Nacharbeit 35/36)

Am 22.12.2026 hat der Nutzer das gemeinsame Inventar als Erweiterung nach dem MVP und die Prüfung an Weltlader, SignalR, Browser und Editor einschließlich zweier Teilnehmer und Wiederverbindung bestätigt. Der frühere Ausschluss für dieses Paket entfällt. Persönlicher Besitz, Handel, Kombination zweier Inventargegenstände, persistente Spielstände und eine Skriptsprache bleiben außerhalb des Umfangs.

In einer Welt können alle Teilnehmer mit **Nimm** einen konfigurierten Gegenstand aufnehmen, ihn untersuchen, am passenden Ziel benutzen, einer dafür vorgesehenen Figur geben oder an einen vorgesehenen Platz zurücklegen. Eine Person kann den Fund einer anderen verwenden. Der gemeinsam sichtbare Bestand übersteht Raumwechsel, leere Räume und Verbindungsabbrüche. Nur die Auswahl und die Rückmeldung zur eigenen Aktion bleiben privat. Der Server prüft den aktuellen Bestand und alle direkten Wirkungen gemeinsam. Die Vorschau im Raumeditor bleibt vom laufenden Spiel getrennt.

Die Referenzwelt zeigt neun Verben in drei Reihen. Auf **Gib**, **Öffne**, **Ziehe** folgen **Schau an**, **Schließe**, **Drücke** und schließlich **Nimm**, **Rede**, **Benutze**. Gehen ist die Standardaktion ohne eigene Taste. **Esc** hebt die Auswahl im Spiel auf. Rechts stehen zwei Reihen mit je vier reinen Bildplätzen ohne Überschrift. Ab dem neunten Fund blättert jeder Spieler mit zwei Pfeilen links davon um je eine Reihe. Eine türkis unterstrichene Taste kündigt die Rechtsklick-Aktion an. Bei Figuren ist das **Rede**, bei sichtbaren Untersuchungszielen und Inventarbildern **Schau an**. Die Aktionszeile zeigt die Auswahl und das Ziel als einen einzigen Befehl. Tastaturhinweise stehen in Tooltips am Chatfeld und an der Aktionszeile.

Mit **Schau an** lassen sich auch ausgewählte Hintergrunddetails untersuchen. Für einzelne Verben sind eigene Antworten möglich. Sonst genügt eine kurze Ablehnung passend zum Verb. Diese Kommentare bleiben privat und verändern weder den Bestand noch den Raum.

Die Referenzwelt erzählt die Nachtregatta ohne auswendig zu lernende Verbenfolgen. Ein verloren gegangener Schlüssel und ein undichtes Nebelhorn sind die Hindernisse. Die Szene mit dem Vogel und dem Futterkasten entfällt nach Sichtfeedback. Zwei nachvollziehbare Zugänge verbinden den Hafen mit der Taverne. Der Außenweg führt vom Talblick über die Küstentreppe auf den Holzsteg. Die Werkstatt liegt direkt über der beleuchteten Treppe im Hafenhaus. Offene Wege haben ihren Ausgang am Bildrand, auch auf beiden Seiten des Talblicks. Türen sind an ihrer sichtbaren Öffnung anklickbar. Ausgänge und Rückwege bleiben unabhängig vom Rätselstand.

## Eigenständige Adventures in Weltpaketen · Planung 40–63

[Der lokale Epic 40](.scratch/adventure-chat/issues/40-adventure-epic.md) enthält die vollständige Planung. Am 30.12.2026 wurden Aufteilung und Testgrenzen für 41–61 bestätigt. Die zusätzlichen Kriterien und die Entwürfe 62 und 63 erweitern die Planung. Die bisherigen Verträge gelten bis zur ausdrücklichen Freigabe und Umsetzung des jeweiligen Pakets.

- Dafür eingerichtete Welten bieten den eigenen Solodurchgang als primären Einstieg an. Jede Aufgabe ist allein lösbar. Getrennte Gruppenpartien bleiben freiwillig. Bestehende Chatwelten behalten ihr bisheriges Verhalten.
- Autoren können künftig Entdeckungen, raumübergreifende Bedingungen, verzweigte Gespräche, lesbare Dokumente und bedienbare Geräte in eigenen Inhalten beschreiben. Journal und persönliche Hilfen unterstützen die freie Reihenfolge.
- Handlungsphasen, Animationen, Szenen und weltbezogener Ton begleiten den Fortschritt. Solospieler können speichern, fortsetzen und nach dem Abschluss weiter erkunden.
- Geräte können bestätigte Eingaben einmalig im nächsten passenden Zeitfenster ausführen. Aufnahmen lassen sich gemeinsam sichern und einzeln bildweise betrachten. Beide Funktionen bleiben deklarativ und an den jeweiligen Durchgang gebunden.
- Ein eigenständiges Beispiel prüft das Zusammenspiel ohne externe Geschichte oder fest eingebaute Rätsellösung. Details, Editorumfang und offene Entscheidungen stehen bei den [Einzelpaketen](PLAN.md). Keine allgemeine Skriptsprache oder automatische Aktionsverkettung.

### Freigegebener Umfang von Ticket 41

Ein Paket kann Solospiele anbieten und den Einstieg voreinstellen. Die bisherige gemeinsame Partie bleibt wählbar. Jede Solopartie trennt Teilnahme, Chat, Bewegung, NPC-Aktivität, Inventar und Objektzustände. Beim Wiederbeitritt innerhalb von 30 Minuten nach Trennung gilt der Start-Spawn mit dem erhaltenen Fortschritt. Der Tab muss den zugehörigen Nachweis vorlegen. Weder eine Durchgangs-ID allein noch die Kopie eines laufenden Tabs dürfen die aktive Verbindung übernehmen. Die Zuordnung ist flüchtig. Getrennte Gruppen, Einladungen und dauerhaftes Speichern folgen in eigenen Tickets.

### Umfang von Ticket 42

Eine dafür eingerichtete Welt erlaubt eigene Gruppen. Wer eine Partie gründet, kann weitere Personen per Code einladen. Später Beigetretene sehen die bereits verteilten Werkzeuge und können sie weitergeben. Ein Mitglied darf eine neue Gruppe beginnen, ohne den Stand der bisherigen Gruppe zu verändern. Eine ungültige oder abgelaufene Einladung führt zur Auswahl zurück. Andere Gruppen, Solospiele, die bisherige gemeinsame Welt und die Editorvorschau bleiben getrennt.

### Umfang von Ticket 43

Autoren können einem Bilddetail eine benannte Erkenntnis und einen Folgetext zuordnen. Beim ersten ausdrücklichen **Schau an** erscheint die Beschreibung. Jede spätere Untersuchung derselben Erkenntnis im Durchgang liefert den jeweiligen Folgetext, auch nach einem Raumwechsel und für andere Teilnehmer. Nur die untersuchende Person sieht die Antwort. Vorbeilaufen, Zeigen und andere Verben lassen den Fortschritt unverändert. Bilddetails ohne Zuordnung behalten ihr Verhalten. Autoren können ihre Angaben im Editor prüfen, speichern, wieder öffnen und in einer getrennten Vorschau ausprobieren.

### Umfang von Ticket 44

Eine Objektaktion kann mehrere Voraussetzungen haben. Alle Gruppen müssen erfüllt sein. Innerhalb einer Gruppe genügt ein passender Objektzustand, Fund oder eine Erkenntnis aus den angebotenen Alternativen. Die Reihenfolge der Lösung ist frei. Bei Ablehnung erscheint der Hinweis der ersten unerfüllten Gruppe. Der Server prüft unmittelbar bei Ausführung und übernimmt direkte Zustandsänderungen, Verbrauch und eine optionale Erkenntnis gemeinsam. Es gibt keine automatische Verkettung. Der Editor unterstützt Bearbeitung, Prüfung, Speichern, erneutes Öffnen und eine getrennte Vorschau.

### Umfang von Ticket 47

Ein Gespräch kann nach einer Frage und Antwort weitere Zeilen beider Sprecher enthalten. Die nächste Auswahl erlaubt Rückfragen, einen Themenwechsel oder einen Abschied. Jeder Besucher liest und entscheidet unabhängig. Erneute Ansprache beginnt beim Einstieg. Bisherige Gespräche behalten ihre Bedienung. Autoren können Verzweigungen prüfen, speichern, erneut öffnen und getrennt vom Spiel erproben.

### Umfang von Ticket 54

Nach einer erfolgreichen Aktion kann sich ein Objekt in mehreren Bildern verändern. Die handelnde Figur kann synchron reagieren. Autoren bestimmen Reihenfolge, Dauer und Zielbild. Ein späterer Beitritt zeigt den aktuellen Stand. Eine weitere Zustandsänderung löst die Bildfolge ab. Spiel und getrennte Editorvorschau verwenden dieselbe Darstellung.

### Umfang von Ticket 56

Ein Weltpaket kann jedem Raum eigene Musik, Umgebung und Klänge für erfolgreich ausgeführte Objektaktionen zuordnen. Musik und Soundeffekte werden getrennt freigegeben und geregelt. Aktionsklänge hört nur die handelnde Person. Wiedereinstieg und Zustandsabgleich lösen keine Wiederholung aus. Der Editor unterstützt Bearbeiten, Prüfen, Speichern, erneutes Öffnen und eine getrennte Hörprobe.

### Umfang von Ticket 59

Solospieler können pro Welt im Browserprofil einen Stand ausdrücklich speichern und nach einem Neustart von Browser und Server laden. Der neue Durchgang stellt Figur, Raum, Standort, Objektzustände, Inventar und Erkenntnisse wieder her. Ein neues Spiel und fehlgeschlagene Schreibvorgänge erhalten den letzten Stand. Ersetzen verlangt eine Bestätigung. Unpassende oder beschädigte Stände führen mit einer Erklärung zur Weltwahl zurück. Gruppen und Vorschau verwenden den Platz nicht.
