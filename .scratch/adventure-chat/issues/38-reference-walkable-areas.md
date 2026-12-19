# 38 – Gehflächen der Referenzwelt

**What to build:** Bei allen sieben Räumen der Referenzwelt Gehflächen mit den sichtbaren Bodenflächen vergleichen, bestätigte Abweichungen korrigieren und die betroffenen Wege und Übergänge in Chromium prüfen.

**Blocked by:** Keine.

**Status:** ready-for-human

Der Benutzer meldete am 19.12.2026 falsche Wege mit Screenshot vom Panorama-Hügelweg und bestätigte die Prüfung aller sieben Räume. Der Screenshot zeigt, wie die Gehfläche rechts neben den Stufen über die Stützmauer verläuft. Der laufende Server lieferte die rechte Treppenmitte (1060,222) als gesperrt und die Stützmauer (960,209) als begehbar. Eine zweite Abweichung war an der linken Treppe reproduzierbar.

## Acceptance criteria

- [x] Alle sieben Räume einschließlich grafischer Hindernisse, Spawns und Ausgänge mit eingeblendeter Gehfläche geprüft.
- [x] Beide Panoramatreppen, unterer Weg und Übergangsanker folgen dem Pflaster. Mauern, Böschung und Bewuchs sind ausgespart.
- [x] Weitere bestätigte Abweichungen in Lounge, Tavernen-Garten, Werkstatt, Kartenweg und Hügelpfad korrigiert. Das geprüfte Hafendeck kommt mit der vorhandenen Geometrie aus.
- [x] Browserprüfungen decken korrigierte Gehziele, blockierte Bildpunkte sowie Übergänge der Rundreise, des Gartens, der Werkstatt und des Hafens ab.

## Raumdaten und Kompatibilität

Der Hügelpfad reicht bis zum sichtbaren oberen Absatz. Im Kartenweg ist die gemalte Türschwelle erreichbar und das Beet ausgespart. In der Lounge sperrt der Fuß des Klingelständers, im Garten sind beide sichtbaren Schwellen erreichbar und in der Werkstatt bleiben Seil und Rohr in den Vordergrundecken ausgespart.

Inhalt 5.10.1 ist ein Patch für die Navigation der mitgelieferten Referenzwelt. Format 1.16.0 bleibt erhalten, weil die Änderung vorhandene Polygone und Punkte verwendet. Spiellogik, Weltverbindungen, Hintergrundbilder, veröffentlichte Schemas und ältere Referenzfixtures bleiben unverändert.

## Prüfergebnisse

- Die vom Server geladenen Gehflächen über den sieben Raumgrafiken vor und nach der Korrektur geprüft. Die Ausgangsfassung scheiterte bei sechs der sieben Raumprüfungen. Der Hafen bestand bereits.
- Alle 272 Serverprüfungen einschließlich der neuen Stichproben und älteren Weltfixtures bestanden.
- Alle sieben ausgewählten Chromium-Tests aus `ReferenceTourJourneyTests`, `ReferenceWorkshopTests` und `GullMailTests` bestanden. Geprüft wurden unter anderem der Klick auf die rechte Treppe bei verschobener Kamera, beide Panoramaübergänge, die Vorschau nach Speichern und Wiederladen, beide Werkstattausgänge und der Weg zum Hafen und zurück.
- TypeScript-Typcheck und Diff-Prüfung bestanden. Die Abnahmekopie liefert Spiel und Editor mit HTTP 200 aus und die Weltvalidierung meldet keine Fehler.
- Bildüberlagerungen und lokale Testprotokolle liegen unter `.scratch/adventure-chat/evidence/38` und in den ignorierten Testausgabeordnern.

## Nacharbeit am Panorama-Hügelweg

Im ersten Abnahmestand akzeptierte die ausgelieferte Geometrie die Mauerkante bei (393,69) und die Fußpunkte (225,300), (245,309) und (1105,302) hinter den Ausgängen. Der linke obere Absatz endet jetzt am sichtbaren Pflaster. Die Ausgänge und zugehörigen Spawns liegen an den Ablaufkanten bei (245,298) und (1090,300). Der Anklickradius beträgt 16 Raumpixel, damit der Weg zur Treppe neben dem Ausgang anwählbar bleibt. Die Nacharbeit ist Inhaltsversion 5.10.2. Das Weltformat bleibt 1.16.0.

Die Live-Geometrie der neuen Abnahmekopie weist die vier genannten Fußpunkte ab und akzeptiert beide Ausgangspunkte sowie den gepflasterten oberen Absatz. Alle 272 Serverprüfungen und alle drei Chromium-Tests aus `ReferenceTourJourneyTests` bestanden erneut. Beide versetzten Ausgänge wurden per Klick im Spiel ausgelöst.

## Manuelle Abnahme

1. In der [lokalen Nachtestkopie](http://127.0.0.1:53812/) am Panorama-Hügelweg starten. Beide Treppen bis zu den oberen Absätzen anklicken. Ein Klick auf die im Screenshot markierte Mauerkante darf die Figur nicht dorthin bewegen.
2. Knapp hinter beide Ausgangsmarkierungen klicken und anschließend über die Markierungen zum Hügelpfad und Kartenweg wechseln. Mit `D` lässt sich die Gehfläche im Spiel ein- und ausblenden.
3. Im Garten die Schwellen zur Lounge und Werkstatt ablaufen. In der Werkstatt die Holztür und das nach Betätigung des Schalters offene Gartengitter ausprobieren.
