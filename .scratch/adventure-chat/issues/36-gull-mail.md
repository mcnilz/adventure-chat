# 36 – Nachtregatta und Hafenwege

**What to build:** Die Nachtregatta führt über einen Brief im Garten zum Startsignal am Kai. Von der Taverne aus sind Waldweg und Werkstatt zwei eigenständige Wege zum Hafen. Ausgänge haben passende Gegenstücke und sichtbare Wegweiser.

**Blocked by:** Keine. Nutzt die abgenommenen Übergänge, Objektwirkungen und Dialogbedingungen. „Ansehen“ und die Leertaste aus Ticket 35 sind lokal verfügbar.

**Status:** ready-for-human

## Nacharbeit vom 19.12.2026

Der Nutzer hat ausdrücklich erlaubt, unplausible Rätsel zu entfernen oder zu ersetzen. Die folgenden Kriterien ersetzen die früheren Vorgaben zu Rohrpost, Briefsperre, Weckruf und Orden.

## Acceptance criteria

- [x] Nela erklärt die Regatta. Der Wanderpokal in der [Kapitänstruhe](35-captains-treasure.md) gehört zur Geschichte. Ein Besuch im Hafen ist jederzeit möglich.
- [x] Die Möwe sitzt auf dem Brief der Turmwärterin. Der Hering liegt bereits im Futterkasten. Wer die Haube zu früh öffnet, kann vor Ort nachfüllen. Die Schublade trennt Fisch und Brief räumlich. Der Brief nennt die beiden Töne. Schließen und erneutes Lesen ändern keine Wege.
- [x] Am Kai erklärt Knut die Bedienung. Ein oder zwei Züge am Balg bestimmen die Länge des nächsten Tons. Der Hebel löst ihn aus. Zwei Teilnehmer können die Arbeit aufteilen. Falsche Folgen lassen sich sofort korrigieren.
- [x] Nach dem Start bleibt das Licht auch beim Verschließen des Horns an. Erst ein Zeichen an die Wärterin bereitet den nächsten Lauf vor. Knut erklärt den Wechsel auch Gästen, die später dazukommen.
- [x] Garten ↔ Waldweg ↔ Hügelpfad ↔ Talblick ↔ Hafen bildet einen durchgehenden Außenweg. Die Abkürzung verläuft vom Garten durch die Werkstatt zur Hafentreppe. Beide Seiten der Werkstatttür und beide Schalter des Gitters wirken jeweils gemeinsam. Jeder Wegweiser nennt den Zielraum.
- [x] Keine zusätzliche Spiellogik für konkrete Rätsel, keine neuen Abhängigkeiten oder Bilddateien. Bestehende Grafiken zeigen die geöffnete Werkstatttür im Steinbogen und den zweiten Schalter an der Treppe. Der frühere Rohrpostautomat entfällt samt Bodenhindernis. Die dafür gezeichneten Bilder und ihre Quellen bleiben erhalten.

Die Inhaltsversion wechselt auf **6.0.0**, weil der frühere direkte Hafenübergang samt Spawn und die Rohrpost wegfallen und bestehende Ausgänge andere Ziele bekommen. **Format 1.16.0** bleibt gültig. Ausschließlich die Referenzwelt setzt die bestehenden Zustände, direkten Wirkungen, Gesprächsbedingungen und Ausgangssperren anders ein. Ältere Weltpakete, veröffentlichte Schemas und Referenzfixtures bleiben unverändert.

## Prüfung der Nachtregatta

- Die abschließende Release-Suite `regatta-final` beendete am 19.12.2026 um 20:06 Uhr alle 440 Prüfungen erfolgreich. 273 Serverfälle und 167 Chromium-Fälle, kein Fehler und kein übersprungener Test. Der Nutzer hatte für den Abschluss etwas Zeit nach 20 Uhr eingeräumt. Die durch den Testlauf neu geschriebenen Aufnahmen aus Ticket 21 sind wieder auf dem ursprünglichen Stand. Diffprüfung bestanden. Menschliche Abnahme ausstehend.
- Lokaler Umsetzungscommit `2a0ab4d`. Der erste Gesamtlauf bestand 273 Server- und 166 von 167 Browserfällen. Die Prüfung von Nelas Winkgeste erwartete noch den früheren zweiten Satz. Nach dem Abgleich mit der neuen Antwort zur Nachtregatta bestanden alle 16 Prüfungen unter `regatta-dialogue`, darunter der betroffene Test. Die Messung der Hand- und Mundbewegungen blieb unverändert.
- Sol und Terra haben Geschichte, Verbindungen und Browserabläufe geprüft und Teile der Änderungen umgesetzt. Ein weiterer Sol-Review fand den fehlenden nächsten Lauf und die einseitig schließende Werkstatttür. Beide Fälle sind korrigiert und mit Chromium geprüft.
- Der erste Weltladeversuch zeigte einen unquotierten Dialog mit Komma. Zusätzlich war der Tafeltext ein Zeichen zu lang. Beides korrigiert. Typcheck und Clientbuild bestanden. 273 Servertests bestanden, einschließlich einer neuen Prüfung von Zielnamen und dem jeweils nächsten Rückweg.
- Die gezielten Läufe `regatta-first` und `regatta-cross` bestanden mit acht Server- und neun Browserfällen bzw. sechs Server- und acht Browserfällen. Die Testmengen überschneiden sich. Unter anderem wurden Kamerascrolling, zwei Spieler an der Truhe und am Horn, die Fehlfolgen, die Tür nach Reconnect, beide Torseiten und die getrennte Editorvorschau geprüft.
- Zusätzliche Auswertung der sieben ausgelieferten Raumdefinitionen. Von der Lounge aus wurden alle über die 58 Aktionen an neun Objekten und die freien Ausgänge erreichbaren Zustände verfolgt. Die Rückwärtssuche erreicht von der Lösung und vom Anfang jeweils sämtliche 9.240 Kombinationen aus Raum und Zustand. Alle 34 Einzelzustände kommen vor. Die Lösung verlangt eine offene Truhe, einen offenen Brief und Licht am Hafen. Diese Auswertung setzt erreichbare Bedienpunkte voraus und simuliert weder Laufwege noch gleichzeitige Aufträge.
- [Abnahmekopie](http://127.0.0.1:53814/) im Spielmodus auf Loopback, beim Start PID 49424, mit eigenem Weltordner unter `.scratch/adventure-chat/evidence/36/regatta-6.0.0`. HTTP 200 und Start in der Lounge bestätigt. Alle 204 HTML-, CSS-, JavaScript-, YAML- und PNG-Dateien der Spielkopie stimmen per SHA-256 mit den geprüften Dateien überein.

- Sieben Chromium-Aufnahmen liegen lokal unter `.scratch/adventure-chat/evidence/36/nachtregatta`. Geprüft wurden unter anderem die offene Werkstatttür, das Gitter, die Truhe, der lesbare Brief, der Talblick und der Lichtkegel am Kai. Am selben Bedienpunkt können sich zwei Figuren optisch überlagern. Am Horn vermitteln Sprechblasen die Tonlänge. Die Referenzwelt spielt dafür keinen Ton ab.

## Manuelle Abnahme

1. In der [Spielkopie](http://127.0.0.1:53814/) Nela fragen, wer die Regatta startet. Durch die rechte Tür in den Garten gehen und mit Ida sprechen. Die Leertaste zeigt die Ziele.
2. Am Futterkasten zuerst **Öffnen** und nach dem Fehlversuch **Drücken**. Jetzt **Ziehen**, **Öffnen** und noch einmal **Öffnen**. Den Brief mit **Ansehen** erneut lesen. Schließen darf keinen Weg entfernen.
3. Über Waldweg, Hügelpfad und Talblick bis zum Hafen gehen. Am linken Rand des Kais zurück zum Talblick wechseln. Auf dem Rückweg in den Hafen die beleuchtete Treppe und den Schalter daneben suchen.
4. Über den Schalter das Gitter öffnen. Eine Person kann in die Werkstatt gehen, die andere am Kai bleiben. Den Torschalter in einem Fenster bedienen und im anderen den Wegweiser prüfen. Auch die Holztür zwischen Werkstatt und Garten von beiden Seiten bedienen.
5. Knut nach der Bedienung fragen. Am Horn **Öffnen**, **Ziehen**, **Drücken**, **Ziehen**, **Ziehen**, **Drücken**. Die beiden Töne können verschiedene Spieler geben. Für einen Fehlversuch beim ersten Ton zweimal ziehen und drücken, danach direkt mit einem Zug neu beginnen.
6. Das Licht auf dem Wasser prüfen. Das Horn schließen, mit Knut reden und **Benutzen** am leuchtenden Turm wählen. Nun kann der nächste Lauf starten. Rätselwirkung, Verständlichkeit, Lesbarkeit und Atmosphäre bleiben der menschlichen Abnahme vorbehalten.

## Historischer Stand vom 18.12.2026

Der Nutzer hat am 18.12.2026 eine weitere eigenständige Runde für Rätsel, Humor und Wartbarkeit mit Sol oder Terra bis 20 Uhr beauftragt. Die Ergänzung zur Orientierung umfasst sichtbare Ausgänge und einen neuen Raum als Ziel der Geschichte.

### Ursprüngliche Kriterien

- [x] Die Rohrpost in der Werkstatt hat drei Ziele. Fehlzustellungen liefern eigene Antworten. Der passende Versand erreicht die Möwe im Garten auch bei zwei Spielern in getrennten Räumen.
- [x] Der Brief lässt sich mit dem Futterfach freilegen, lesen und wieder verschließen. Ein Fehlversuch im Garten ist vor Ort korrigierbar.
- [x] Der geöffnete Brief gibt den Hafen frei. Das Nebelhorn kann den Leuchtturmwärter wecken. Knut hat dafür eine Auszeichnung. Der Rückweg bleibt auch bei geschlossenem Brief zugänglich.
- [x] Erfolgreiche Zustandswechsel erhalten eine private Reaktion. Die eigene laufende Chatnachricht hat Vorrang. Bei Gesten und NPC-Reaktionen bleibt der Blick auf die Szene frei.
- [x] Ida reagiert auf den Rätselstand. Nela gibt einen Einstieg in die Geschichte. Die Führung bleibt erreichbar.
- [x] Offene Ausgänge haben bereits ohne Tastendruck einen sichtbaren Hinweis. Bei Mauszeiger oder Leertaste lässt sich das Ziel ablesen. Die Markierungen folgen der Kamera und dem aktuellen Sperrzustand.
- [x] Keine rätselspezifische Laufzeitlogik. Vorhandenes Autorenformat, bestehende ältere Fixtures, Browserprüfungen, Typcheck, Clientbuild, Gesamtsuite und Diff-Review.
- [x] Der Kartenweg folgt dem Pflaster zwischen den beiden Laternen. Die Kurve ist bis zum unteren Rand begehbar. Im Hof bleiben Tisch und Beet gesperrt.

### Ursprüngliche Umsetzung und Entscheidungen

- Die sieben Räume der Referenzwelt verwenden dieselben Navigationsregeln. Türkise Pfeile sitzen auf Türflächen und Bodenübergängen. Der Mauszeiger hebt das gewählte Ziel hervor. Gedrückthalten der Leertaste zeigt die Zielnamen im sichtbaren Ausschnitt. Die alten Namen „Weiter“ und „Zurück“ auf der Rundreise sind durch konkrete Ortsnamen ersetzt. Der Garten zeigt einen zusätzlichen Wegweiser über der Mauer, solange der Brief offen liegt.
- Die Rohrpost wartet nach erfolgreicher Zustellung auf das Schließen des Briefs. Bis dahin kann eine zweite Person den Versand und damit eine laufende Ablenkung nicht versehentlich wiederholen. Wer im Hafen bleibt, kann jederzeit zurück in den Garten. Das Nebelhorn lässt sich am Kai separat zurücksetzen.
- Der Leuchtturm reagiert auf einen Ruf vom Kai. Beim Wecksignal verändert eine direkte Wirkung das Licht. Korken und Blasebalg können in beliebiger Reihenfolge vorbereitet werden. Knut hat im Anschluss neue Antworten. Der volle Bart hat eine eigene Sprechphase.
- `PlayerInteractions` zeigt nach einer bestätigten Zustandsänderung den Anzeigenamen in einer privaten Sprechblase. `ObjectActionFlow` reicht den Namen der Zieldarstellung weiter. Laufende Aufträge, unveränderte Zielzustände, Gesten und NPC-Reaktionen erhalten keinen zusätzlichen Kommentar. Die nächste Aktion räumt eine private Beobachtung weg. Eine noch laufende Chatnachricht hat Vorrang. Die bisherige Fehleranzeige hindert die nächste Erfolgsreaktion nicht.
- `exit-signs.ts` trennt Wegweiser und Beschriftung von der Darstellung der Objekte und NPCs. Der Spielrenderer verwendet die freigegebenen Ausgänge aus dem Raumzustand. Die Editorvorschau zeichnet mit demselben Renderer. Die normalen Regeln für Erreichbarkeit, Sperren und Raumwechsel bleiben erhalten. [Architektur](../../../ARCHITECTURE.md)
- Referenzinhalt 5.10.0 als additive Minor-Version für den Hafen, Knut und zusätzliche Rätsel. Format 1.16.0 bleibt unverändert. Anzeigenamen sind weiterhin Text ohne Steuerfunktion. Die Darstellung bereits vorhandener Namen nach einer Aktion erweitert auch in älteren Welten die lokale Rückmeldung. Für Autoren bleiben dieselben Daten gültig, mit unveränderter Semantik von Aktionen, Zuständen, Zielreferenzen und Sperren. Kein neues Formatfeld, keine Änderungen an veröffentlichten Schemas oder älteren Fixtures, keine neuen Abhängigkeiten. [Bildherkunft und Generatoren](../../../worlds/reference/ART-PROVENANCE.md)
- Nach dem Screenshot des Nutzers wurde die Gehfläche von `tour-map` entlang der Pflasterkanten neu gesetzt. Die Raumgröße, Anschlusspositionen, Kamera und Wegfindung bleiben gleich. Die Korrektur betrifft nur diesen Raum der Referenzwelt. Für die Orientierung am Startpunkt liegen die Pfeile von Bodenausgängen mit genügend Platz unter den Füßen der Figur.

### Ursprüngliche Prüfung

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

#### Abschlussprüfung zum lokalen Commit `5b39225`

- TypeScript-Typcheck, Clientbuild, Release-Build und Diff-Prüfung bestanden. Im Gesamtlauf `harbour36-final` waren alle 268 Serverprüfungen und 161 der 166 E2E-Prüfungen grün. Vier Prüfungen für historische Editor-Upgrades entfernten Knuts Figurenblatt aus ihren temporären Weltkopien, ließen aber seinen Dialog stehen. Die rückgestuften Kopien starten nun ohne Hafen-NPC. Der fünfte Test prüft die unveränderten Anforderungen an Fußpunkt und pixelgenaue Wiedergabe jetzt auch für Knut. Die veröffentlichten älteren Referenzdateien blieben unverändert.
- Nach der Korrektur des Kartenwegs und der Tests bestanden unter `path36` alle 268 Serverprüfungen und 16 ausgewählte E2E-Prüfungen einschließlich der fünf betroffenen Fälle. Unter `curve36` waren die 268 Serverprüfungen sowie die beiden Prüfungen für Rundreise und Editor erneut grün. Die abschließende Anpassung der Pfeile wurde unter `signs36` mit allen 268 Serverprüfungen und acht E2E-Prüfungen für Klicks, Hinweise und Rundreise geprüft. Ein weiterer vollständiger Browserlauf hätte das Zeitfenster bis 20 Uhr überschritten.
- Die drei Ansichten der Gehflächen wurden in Chromium geprüft. Die lokale Kopie antwortete mit HTTP 200 und lieferte die beiden zuletzt gebauten Wegweisermodule unverändert aus. Die gestalterische Abnahme steht aus.


Die ursprüngliche Spielkopie auf Port 53440 dokumentiert die frühere Hafenpost. Für die aktuelle Abnahme gilt die Nachtregatta auf Port 53814.
