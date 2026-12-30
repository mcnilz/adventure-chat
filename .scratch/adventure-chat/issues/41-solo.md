# 41 – Eigenen Solodurchgang starten

**What to build:** Eine Welt kann den Einstieg ins Solospiel anbieten und vorauswählen. Zwei Personen beginnen unabhängig voneinander am selben Start-Spawn.

**Blocked by:** Keine.

**Status:** ready-for-human

## Acceptance criteria

- [x] Eine Person nimmt den letzten Pinsel. In der zweiten Partie liegt er weiter da. Bewegung, Chat, NPCs und Fortschritt bleiben getrennt.
- [x] Ein erneuter Einstieg während des laufenden Durchgangs stellt die richtige Zuordnung wieder her. Eine fremde Durchgangs-ID allein gestattet keinen Beitritt. Bisherige Chatwelten behalten ihren Einstieg.
- [x] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Zwei Browser, echte Beitritte, Raumwechsel, Verbindungsabbruch und abgewiesener Fremdzugriff über SignalR.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 1.

## Freigabe zur Umsetzung · 30.12.2026

Der Benutzer bestätigte „Ticket 41 so umsetzen“. Pro Tab und Welt ein eigener Solodurchgang. Nach Neuladen oder Verbindungsabbruch kann der Tab bis 30 Minuten nach Trennung am Start-Spawn mit erhaltenem Fortschritt wieder einsteigen. Ein duplizierter Tab darf die aktive Partie nicht übernehmen. Ein Serverneustart beendet die flüchtigen Durchgänge. Dauerhaftes Speichern folgt separat.

## Technischer Stand und Review

- Weltformat 1.18.0 ergänzt optional den vorausgewählten Spieleinstieg. Die Minor-Einstufung folgt aus unveränderten Defaults und unveränderter Raumsemantik. Das neue Raumschema entspricht bis auf die ID 1.17.0. Vorhandene Schemabündel, ältere Referenzfixtures und gelieferte Welten bleiben unverändert. Keine neuen Abhängigkeiten.
- Eigene Sitzungsverwaltung und SignalR-Gruppen je Solodurchgang, einschließlich verzögerter Aktionen und NPC-Bewegungen. Wiederaufnahme nur mit Kennung und unabhängigem Nachweis. In einem Tab steht pro Welt der letzte Solostart zur Wiederaufnahme bereit. Gemeinsam bleibt die normale gemeinsame Welt, ohne Einladungen oder separate Gruppen.
- Der Review mit Sol ergab drei Korrekturen. Der Wiedereinstiegspunkt ist auch vor entfernten Objektwirkungen geschützt. Durchgänge verwenden bis zum Reset dieselben Raumdefinitionen. Änderungen des Spieleinstiegs erhalten Kommentare auch bei kompakten Manifesten. Ein erfolgreiches Speichern eines Raums setzt die Durchgänge der betroffenen Welt zurück. Die reine Vorschau tut das nicht.

## Prüfbelege · 30.12.2026

Die markierten Kriterien bezeichnen den technisch geprüften Stand. Eine menschliche Abnahme ist noch offen.

- TypeScript-Typcheck und Clientbuild bestanden. 301 Servertests im abschließenden Release-Lauf bestanden. Keine Änderungen an alten Schemas oder Referenzfixtures. Diffprüfung ohne Befund.
- Zwischenstand der vollständigen Release-Browsersuite mit 204 von 206 bestandenen Fällen. Der Test für duplizierte Tabs erwartete die neue Meldung beim bereits gestarteten Server mit älterem Wortlaut. Die Gestenprobe im Editor sah im 350-ms-Fenster nur eine Handposition.
- Auf dem korrigierten Stand bestanden alle sechs neuen bzw. erweiterten Solofälle im Debug- und Release-Nachtest einschließlich echtem Verbindungsabbruch, Startpunkt und Editor-Reset. Die Gestenprobe schlug im ersten gemeinsamen Release-Nachtest noch einmal fehl und bestand anschließend isoliert unverändert. Im abschließenden gemeinsamen Release-Nachtest bestanden alle sieben Fälle. Kein zweiter kompletter Browserlauf. Der zeitabhängige Gestentest bleibt zu beobachten.
- Die drei vom Gesamtlauf erzeugten Bildänderungen an den Belegen von Ticket 21 wurden auf ihren ursprünglichen Stand zurückgesetzt. Ticket 41b ist ausschließlich geplant.

## Manuelle Abnahme

1. [Spielkopie öffnen](http://127.0.0.1:54241/). In zwei unabhängig geöffneten Tabs jeweils **Solo-Probe** wählen. Prüfen, dass **Solo** vorausgewählt ist. Mit verschiedenen Namen starten.
2. Nur im ersten Tab in der Lounge **Drücke** auf die Messingklingel wählen. Nela reagiert dort. Im zweiten Tab bleiben Klingel und Nela unverändert. Auch Chat und Figuren dürfen nicht in den jeweils anderen Durchgang gelangen.
3. Im ersten Tab einen anderen Raum betreten und neu laden. Dieselbe Welt und **Spiel fortsetzen** wählen. Die Figur beginnt in der Lounge, die Klingel bleibt betätigt. Den laufenden Tab duplizieren. Eine parallele Wiederaufnahme darf die erste Partie nicht übernehmen. **Neues Spiel** beginnt unabhängig.
4. Über **Zur Weltwahl** die Referenzwelt wählen. Die bisherige gemeinsame Welt hat keine zusätzliche Spielartenauswahl. Bei **Solo-Probe** kann auch **Gemeinsam** gewählt werden.
5. [Abnahmeeditor öffnen](http://127.0.0.1:54241/editor.html?worldId=solo). Die Vorschau lässt die laufende Partie unberührt. Erst zum Schluss in der Testkopie den Spieleinstieg wechseln, einen Raum speichern und erneut öffnen. Die Weltwahl zeigt nach Neuladen den neuen Standard. Das Speichern beendet die laufenden Durchgänge dieser Testwelt. Danach wieder **Solo vorauswählen** einstellen und speichern.

Grenzen der Kopie: lokale, flüchtige Abnahmeumgebung mit separaten Weltdateien. Die Kopie mit eigener Welt-ID verwendet keine Musikzuordnung der Referenzwelt. Es gibt keine Speicherung über Serverneustarts. Die menschliche Abnahme steht aus.
