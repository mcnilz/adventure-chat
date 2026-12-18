# 36 – Hafenpost und Wegweiser

**What to build:** Drei verbundene Rätsel und ein begehbarer Hafen in der Referenzwelt. Nela, Ida und Hafenmeister Knut begleiten die Suche mit eigenen Dialogen. Sichtbare Wegweiser helfen in allen Räumen bei der Orientierung.

**Blocked by:** Keine. Nutzt die abgenommenen Übergänge, Objektwirkungen und Dialogbedingungen. „Ansehen“ und die Leertaste aus Ticket 35 sind lokal verfügbar.

**Status:** ready-for-human

Der Nutzer hat am 18.12.2026 eine weitere eigenständige Runde für Rätsel, Humor und Wartbarkeit mit Sol oder Terra bis 20 Uhr beauftragt. Die Ergänzung zur Orientierung umfasst sichtbare Ausgänge und einen neuen Raum als Ziel der Geschichte.

## Acceptance criteria

- [x] Die Rohrpost in der Werkstatt hat drei Ziele. Fehlzustellungen liefern eigene Antworten. Der passende Versand erreicht die Möwe im Garten auch bei zwei Spielern in getrennten Räumen.
- [x] Der Brief lässt sich mit dem Futterfach freilegen, lesen und wieder verschließen. Ein Fehlversuch im Garten ist vor Ort korrigierbar.
- [x] Der geöffnete Brief gibt den Hafen frei. Das Nebelhorn kann den Leuchtturmwärter wecken. Knut hat dafür eine Auszeichnung. Der Rückweg bleibt auch bei geschlossenem Brief zugänglich.
- [x] Erfolgreiche Zustandswechsel erhalten eine private Reaktion. Die eigene laufende Chatnachricht hat Vorrang. Bei Gesten und NPC-Reaktionen bleibt der Blick auf die Szene frei.
- [x] Ida reagiert auf den Rätselstand. Nela gibt einen Einstieg in die Geschichte. Die Führung bleibt erreichbar.
- [x] Offene Ausgänge haben bereits ohne Tastendruck einen sichtbaren Hinweis. Bei Mauszeiger oder Leertaste lässt sich das Ziel ablesen. Die Markierungen folgen der Kamera und dem aktuellen Sperrzustand.
- [x] Keine rätselspezifische Laufzeitlogik. Vorhandenes Autorenformat, bestehende ältere Fixtures, Browserprüfungen, Typcheck, Clientbuild, Gesamtsuite und Diff-Review.
- [x] Der Kartenweg folgt dem Pflaster zwischen den beiden Laternen. Die Kurve ist bis zum unteren Rand begehbar. Im Hof bleiben Tisch und Beet gesperrt.

## Umsetzung und Entscheidungen

- Die sieben Räume der Referenzwelt verwenden dieselben Navigationsregeln. Türkise Pfeile sitzen auf Türflächen und Bodenübergängen. Der Mauszeiger hebt das gewählte Ziel hervor. Gedrückthalten der Leertaste zeigt die Zielnamen im sichtbaren Ausschnitt. Die alten Namen „Weiter“ und „Zurück“ auf der Rundreise sind durch konkrete Ortsnamen ersetzt. Der Garten zeigt einen zusätzlichen Wegweiser über der Mauer, solange der Brief offen liegt.
- Die Rohrpost wartet nach erfolgreicher Zustellung auf das Schließen des Briefs. Bis dahin kann eine zweite Person den Versand und damit eine laufende Ablenkung nicht versehentlich wiederholen. Wer im Hafen bleibt, kann jederzeit zurück in den Garten. Das Nebelhorn lässt sich am Kai separat zurücksetzen.
- Der Leuchtturm reagiert auf einen Ruf vom Kai. Beim Wecksignal verändert eine direkte Wirkung das Licht. Korken und Blasebalg können in beliebiger Reihenfolge vorbereitet werden. Knut hat im Anschluss neue Antworten. Der volle Bart hat eine eigene Sprechphase.
- `PlayerInteractions` zeigt nach einer bestätigten Zustandsänderung den Anzeigenamen in einer privaten Sprechblase. `ObjectActionFlow` reicht den Namen der Zieldarstellung weiter. Laufende Aufträge, unveränderte Zielzustände, Gesten und NPC-Reaktionen erhalten keinen zusätzlichen Kommentar. Die nächste Aktion räumt eine private Beobachtung weg. Eine noch laufende Chatnachricht hat Vorrang. Die bisherige Fehleranzeige hindert die nächste Erfolgsreaktion nicht.
- `exit-signs.ts` trennt Wegweiser und Beschriftung von der Darstellung der Objekte und NPCs. Der Spielrenderer verwendet die freigegebenen Ausgänge aus dem Raumzustand. Die Editorvorschau zeichnet mit demselben Renderer. Die normalen Regeln für Erreichbarkeit, Sperren und Raumwechsel bleiben erhalten. [Architektur](../../../ARCHITECTURE.md)
- Referenzinhalt 5.10.0 als additive Minor-Version für den Hafen, Knut und zusätzliche Rätsel. Format 1.16.0 bleibt unverändert. Anzeigenamen sind weiterhin Text ohne Steuerfunktion. Die Darstellung bereits vorhandener Namen nach einer Aktion erweitert auch in älteren Welten die lokale Rückmeldung. Für Autoren bleiben dieselben Daten gültig, mit unveränderter Semantik von Aktionen, Zuständen, Zielreferenzen und Sperren. Kein neues Formatfeld, keine Änderungen an veröffentlichten Schemas oder älteren Fixtures, keine neuen Abhängigkeiten. [Bildherkunft und Generatoren](../../../worlds/reference/ART-PROVENANCE.md)
- Nach dem Screenshot des Nutzers wurde die Gehfläche von `tour-map` entlang der Pflasterkanten neu gesetzt. Die Raumgröße, Anschlusspositionen, Kamera und Wegfindung bleiben gleich. Die Korrektur betrifft nur diesen Raum der Referenzwelt. Für die Orientierung am Startpunkt liegen die Pfeile von Bodenausgängen mit genügend Platz unter den Füßen der Figur.

## Review und Prüfschritte

- Sol-Teilaufgaben für Möwe, Rohrpost, Horn und Leuchtfeuer sowie Browserprüfungen. Nach dem Review verwenden die beiden mechanischen Requisiten gemeinsame Zeichenfunktionen. Der Möwengenerator behält seinen eigenen Polygonzeichner. Nach dem Fehlversuch liegt der Hering nicht mehr unter der Haube.
- Der erste Weltladeversuch lehnte ein wirkungsloses Objekt ohne Aktionen ab. Ein gemeinsames Bild für Licht und Horn machte auch den Lichtstrahl als Horn anklickbar. Nun ist der Turm ein eigenständiges Ziel mit dem Ruf und einer verschlafenen Antwort. Knuts Gesprächspunkt ist im zulässigen Abstand. Die Markermitte kleiner Randübergänge bleibt am tatsächlichen Ziel.
- Manueller Durchgang im Browser mit Mara von der Lounge über Nelas Fischfrage und die Rohrpost bis zur Ernennung durch Knut. Nach dem Durchgang wurden Horn und Brief wieder geschlossen. Der Ruf zum Turm und die Bedienung der Postmöwe haben anschließend etwas mehr Platz für ihre Sprechblasen erhalten.
- Der erste Gesamtlauf zeigte eine abgeschnittene siebte Option nach Nelas Klingel. Drei Reihen mit kompakteren Abständen machen die Führung wieder vollständig sichtbar. Die erneute Browserprüfung am korrigierten Stand und der automatische Durchgang bis zur Werkstatt bestätigen dies. Lange externe Fragen bleiben scrollbar.
- Zusätzliche lokale Prüfung der in den drei Rätselräumen deklarierten 55 Objektaktionen. Alle 23 Zustände sind erreichbar. Bei 385 Kombinationen von Objektzuständen und Aufenthaltsort sind sowohl Lösung als auch Rücksetzen möglich. Diese Auswertung betrachtet einen Spieler und die drei direkten Raumverbindungen. Sie setzt erreichbare Bedienpunkte voraus und simuliert keine Laufwege, Türschalter oder zeitgleichen Spieleraktionen. Dafür dienen die Browser- und Serverprüfungen.
- Eine isolierte Neugenerierung der fünf Grafikskripte liefert 28 PNGs mit identischen SHA-256-Werten, darunter vier bereits vorhandene Mundblätter. Alle 128 Mundpixel von Knut liegen in seiner Kontur. Die Rückansicht ist frei. Die beiden Vorlagen der integrierten Bilderzeugung sind separat lokal archiviert.
- Die lokale [Spielkopie](http://127.0.0.1:53440/) liegt unter `.scratch/adventure-chat/evidence/36/path/` mit eigenem Weltordner im Spielmodus. Sie lauscht nur auf der Loopback-Adresse. Beim Start am 18.12.2026 PID 48468. Alle 204 enthaltenen HTML-, CSS-, JavaScript-, YAML- und PNG-Dateien stimmen im SHA-256-Vergleich mit dem Arbeitsstand überein.
- Vier lokale Aufnahmen unter `.scratch/adventure-chat/evidence/36/` zeigen die Orientierung in der Lounge (`reference-treasure-hints.png`), die beschriftete Abzweigung im Kartenweg (`reference-exit-sign-scrolled.png`), Friedas offenen Brief (`gull-mail-letter.png`) und den Lichtkegel im Hafen (`gull-mail-harbour.png`).
- Ein zusätzlicher Sol-Abgleich fand bei der korrigierten Gehfläche keine Fehlstelle. Die Aufnahmen `reference-tour-map-courtyard.png`, `reference-tour-map-path.png` und `reference-tour-map-exit.png` zeigen die grüne Markierung vom Hof bis zum Ausgang. Der mittlere Ausschnitt stellt die Kameraposition aus dem Feedback nach.
- Die ältere lokale Kopie auf Port 53439 blieb für laufende Sitzungen unverändert. Die geänderte Kopie hat einen eigenen Weltzustand.

### Abschlussprüfung zum lokalen Commit `5b39225`

- TypeScript-Typcheck, Clientbuild, Release-Build und Diff-Prüfung bestanden. Im Gesamtlauf `harbour36-final` waren alle 268 Serverprüfungen und 161 der 166 E2E-Prüfungen grün. Vier Prüfungen für historische Editor-Upgrades entfernten Knuts Figurenblatt aus ihren temporären Weltkopien, ließen aber seinen Dialog stehen. Die rückgestuften Kopien starten nun ohne Hafen-NPC. Der fünfte Test prüft die unveränderten Anforderungen an Fußpunkt und pixelgenaue Wiedergabe jetzt auch für Knut. Die veröffentlichten älteren Referenzdateien blieben unverändert.
- Nach der Korrektur des Kartenwegs und der Tests bestanden unter `path36` alle 268 Serverprüfungen und 16 ausgewählte E2E-Prüfungen einschließlich der fünf betroffenen Fälle. Unter `curve36` waren die 268 Serverprüfungen sowie die beiden Prüfungen für Rundreise und Editor erneut grün. Die abschließende Anpassung der Pfeile wurde unter `signs36` mit allen 268 Serverprüfungen und acht E2E-Prüfungen für Klicks, Hinweise und Rundreise geprüft. Ein weiterer vollständiger Browserlauf hätte das Zeitfenster bis 20 Uhr überschritten.
- Die drei Ansichten der Gehflächen wurden in Chromium geprüft. Die lokale Kopie antwortete mit HTTP 200 und lieferte die beiden zuletzt gebauten Wegweisermodule unverändert aus. Die gestalterische Abnahme steht aus.

## Manuelle Abnahme

1. Die [lokale Spielkopie](http://127.0.0.1:53440/) in einem oder zwei Fenstern öffnen. In der Lounge mit und ohne Leertaste die Tür suchen. Die Klingel drücken und bei Nela alle sieben Angebote einschließlich der Führung prüfen. Nach frischem Fisch fragen.
2. Im Garten Ida nach dem Brief und der Adresse fragen. Eine Person kann hier warten, während die andere durch den Steinbogen rechts in die Werkstatt geht. In der Werkstatt bei geschlossenem Tor und nach Betätigung des Torschalters die Wegweiser vergleichen.
3. Links in der Werkstatt die Rohrpost öffnen und benutzen. Die Antwort aus der Bar abwarten. Durch Drücken zum Anker wechseln, noch einmal benutzen und die Antwort vom Hafenamt lesen. Erneut drücken und die Rohrpost mit der Mondsichel benutzen. Der Fisch sollte jetzt im Garten angekommen sein.
4. Das Futterfach zunächst öffnen. Nach dem Schlucken den roten Knopf drücken. Dann das Fach herausziehen, den Deckel öffnen und den freigelegten Brief öffnen. Ida noch einmal auf Frieda ansprechen. Der Weg zum Hafen erscheint über dem Gartentisch.
5. Im Hafen Knut nach dem dunklen Turm fragen. Das kobaltblaue Fenster des Leuchtturms mit „Benutzen“ anklicken. Den Trichter des Nebelhorns öffnen, den Balg aufziehen und den Hebel drücken. Das Licht auf dem Wasser und Knuts Antwort auf die Frage nach dem Orden prüfen.
6. Das Horn mit „Schließen“ zurücksetzen. Über die linke Treppe in den Garten zurückkehren und den Brief schließen. Alternativ kann eine zweite Person den Brief vor der Rückkehr schließen. Der Ausgang zurück bleibt benutzbar. Die Rohrpost in der Werkstatt sollte wieder geschlossen sein.
7. Über den Pfeil auf dem Pflaster zum Kartenweg gehen. Im Spiel mit D die Gehfläche anzeigen. Vom Hof über die obere Kurve bis unter die rechte Laterne gehen. Die unteren Pflastersteine müssen erreichbar sein, das Gebüsch am Lampenfuß muss gesperrt bleiben. D erneut drücken. Am anderen Ende des scrollenden Raums den Pfeil zum Hügelpfad mit der Maus berühren und die Beschriftung prüfen.

Die Zustände gelten gemeinsam für die laufende Welt. Ein Neustart setzt sie zurück. Humor, Schwierigkeitsgrad und optische Einbindung bleiben Gegenstand der menschlichen Abnahme.
