# 38 – Gehflächen der Referenzwelt

**What to build:** Bei allen sieben Räumen der Referenzwelt Gehflächen mit den sichtbaren Bodenflächen vergleichen, bestätigte Abweichungen korrigieren und die betroffenen Wege und Übergänge in Chromium prüfen.

**Blocked by:** Keine.

**Status:** done

Am 30.12.2026 bestätigte der Benutzer nach seinem Spieltest die Abnahme aller umgesetzten Tickets mit „Alles umgesetzte“.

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

## Nacharbeit zu den Randausgängen

Nutzerfeedback vom 20.12.2026 zum Hügelpfad. Alle Räume der mitgelieferten Welten auf die Lage der Übergänge prüfen. Pfeile, Klickflächen und Laufziele an die sichtbaren Wegenden legen.

- [x] 36 Ausgänge in 18 Räumen geprüft, 21 Ausgänge in zwölf Räumen korrigiert. Sol prüfte die technische Umsetzung und die Testabdeckung, Terra verglich die Koordinaten mit den Hintergründen.
- [x] In der Referenzwelt liegen sechs Klickflächen bündig am Bildrand. Am Hügelpfad liegen die Pfeilmitten bei (16,268) und (624,272). Der Waldweg endet rechts am Hügelpfad und unten im Hof am Garten. Garten und Kai haben je einen seitlichen Übergang. Am Talblick endet das Pflaster vor den Bildrändern. Seine beiden Übergänge bleiben an den Treppen.
- [x] In Karten- und Scrollwelt enden die schematischen Wege teils 20 Pixel vor dem Bildrand. Die Klickflächen schließen mit dem gezeichneten Weg ab. In der Kartenwelt führen die gemalten Türen zur Karte zurück. Der Zugang zur Demorunde liegt unten auf dem Gartenpflaster.
- [x] Bei einer bis zum unteren Raumrand reichenden Klickfläche zeigt der Pfeil nach unten. Die Debug-Beschriftung berücksichtigt die Raumbreite. Die Ankunftspunkte liegen so weit im Raum, dass die Figur sichtbar bleibt.

Die Patchversionen 6.0.1 der Referenzwelt und 1.1.1 der beiden Demowelten korrigieren Positionen und Gehflächen bei gleichbleibenden Verbindungen. Die Formate 1.16.0 und 1.5.0 bleiben unverändert. Die Richtung der Pfeile ist eine Darstellungshilfe. Die Bedeutung von `bounds`, `radius` und `position` für Klicks und Raumwechsel bleibt erhalten. Keine neuen Abhängigkeiten, Änderungen an veröffentlichten Schemas, älteren Referenzfixtures oder Grafiken.

Die zusätzlichen Wegpunkte scheiterten vor der Korrektur in Garten, Waldweg, Hügelpfad und Hafen. Danach bestanden alle 273 Serverprüfungen. Typcheck und Clientbuild bestanden. Screenshots der isolierten Prüfkopie liegen unter `.scratch/adventure-chat/evidence/38/rand-6-0-1`. Die Kopie enthält dieselben 18 Raumdateien und startet zur Abnahme der Referenzwelt am Hügelpfad. Der reguläre Start bleibt in der Lounge.

### Prüfung des Umsetzungscommits `005abea`

- Alle elf gezielten Chromium-Prüfungen mit den aktuellen Raumdaten bestanden. Sie decken unter anderem die äußersten Klickpositionen, Pfeilrichtung und Hervorhebung, den normalen Gehpunkt an der früheren rechten Markierung, die Kameraverschiebung und das erneute Laden im Editor ab. Die echte Prüfkopie wechselte am Hügelpfad per Randklick zum Waldweg, zurück und zum Talblick. Diff und Screenshots geprüft.
- Im Debug-Gesamtlauf bestanden 273 von 273 Serverfällen und 164 von 167 Browserfällen. Die zuletzt ergänzte Prüfung der aktuellen Kartenwelt und die erweiterten Klicktests sind im gezielten Lauf enthalten. Der Serverlauf wurde nach der letzten Gartenkorrektur vollständig wiederholt und bestand.
- Drei Debug-Fehler blieben auch bei separater Wiederholung und in der Vergleichskopie mit Client und Referenzwelt aus `0de9253` reproduzierbar. In `ObjectActorAnimationTests` und `ReferenceWorkshopEditorTests` fehlte nach fünf Sekunden die Speicherbestätigung der Werkstatt. `EditorPreviewDrawsTheSameGestureAndMouthPhases` erfasste nur eine Handphase. Die drei Fälle bestanden auf dem neuen Stand im Release-Build. Keine Zeitlimits oder Erwartungen gelockert. Die TRX-Protokolle liegen unter `TestResults/edges38`.
- Die menschliche Sichtabnahme der neuen Randpositionen steht aus.

## Manuelle Abnahme der Randausgänge

1. In der [lokalen Prüfkopie](http://127.0.0.1:53816/) die Referenzwelt betreten. Am Hügelpfad mit `D` die Gehfläche einblenden. Die Pfeile müssen vollständig auf dem Weg liegen. Links bis an den Bildrand fahren und über „Waldweg“ wechseln.
2. Am Waldweg rechts zurück zum Hügelpfad klicken. Am rechten Wegende zum Talblick wechseln. Dort beide Treppen und den Weg zum Hafen prüfen. Links am Kai geht es zum Talblick zurück.
3. Vom Hügelpfad aus erneut links wechseln. Auf dem Waldweg nach links bis zum Hof laufen und am unteren Rand in den Garten gehen. Dort rechts auf dem Pflaster zurückwechseln.
4. In der Kartenwelt über den rechten braunen Kartenort in den Garten wechseln. Am unteren Pflasterrand beginnt die Demorunde. In der Scrollwelt beginnt sie in der Galerie. Die Pfeile auf den schmalen Wegenden in beiden Richtungen ausprobieren.

## Frühere manuelle Abnahme am Panorama-Hügelweg

1. In der [lokalen Nachtestkopie](http://127.0.0.1:53812/) am Panorama-Hügelweg starten. Beide Treppen bis zu den oberen Absätzen anklicken. Ein Klick auf die im Screenshot markierte Mauerkante darf die Figur nicht dorthin bewegen.
2. Knapp hinter beide Ausgangsmarkierungen klicken und anschließend über die Markierungen zum Hügelpfad und Kartenweg wechseln. Mit `D` lässt sich die Gehfläche im Spiel ein- und ausblenden.
3. Im Garten die Schwellen zur Lounge und Werkstatt ablaufen. In der Werkstatt die Holztür und das nach Betätigung des Schalters offene Gartengitter ausprobieren.
