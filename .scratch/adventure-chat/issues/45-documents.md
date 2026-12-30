# 45 – Dokumente lesen und wieder öffnen

**What to build:** Spieler lesen mehrseitige Texte und Grafiken an einem Ort oder aus dem Inventar, ohne die Figur zu versetzen.

**Blocked by:** Keine.

**Status:** ready-for-human

Lokaler Commit `53e367a`. Die Abnahme wurde ausdrücklich auf später verschoben.

## Acceptance criteria

- [x] Ein Faltplan und ein Brief lassen sich vergrößern, blättern und schließen. Text bleibt auch in kleinem Spielfenster lesbar.
- [x] Blättern bleibt privat. Schließen stellt die Spielbedienung wieder her. Raumwechsel und der Verlust eines nur vorübergehend verfügbaren Funds schließen die Ansicht sauber.
- [x] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Weltlader bei fehlendem Bild und ungültiger Seite. Browser mit zwei Lesern, Größenwechsel und Escape.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 5.

## Entscheidungen

Direkter Folgeauftrag ohne Rückfragen. Klartext mit Absätzen und optionalen PNGs, 1 bis 16 Seiten, lokaler Zoom von 100 bis 200 Prozent. Bei jedem Öffnen beginnt die Ansicht auf Seite eins. Dauerhaft archivierte Belege folgen im Journal.

Die optionalen Seiten liegen direkt am Bilddetail oder Fund. [Format 1.21.0](../../../CONTENT-FORMAT.md#dokumente-ab-1210) ist eine additive Minor-Version. Alte Welten verwenden die bisherigen Beschreibungen weiter. Sol hat Server, Schemata und Ladeprüfungen umgesetzt, Terra Editor und Vorschau. Die [Möwenpost](../../../worlds/post/world.yaml) ist ein eigenes Weltpaket. Keine neue Abhängigkeit.

## Prüfbelege · 30.12.2026

Die Häkchen stehen für die technische Prüfung. Der vollständige Release-Lauf bestand mit 345 Serverfällen und 219 Browser- und SignalR-Fällen ohne Auslassungen. Review von Client, Editor, Formatgrenzen und Datenaustausch ohne offenen Befund. Ältere Schemas und Fixtures unverändert. Drei automatisch erzeugte Bildänderungen zu Ticket 21 zurückgenommen.

- Typprüfung, Clientbuild und Release-Serverlauf mit 345 Fällen bestanden. Unter den 15 neuen Fällen waren zwei zuerst rot. Überlange Seiteninhalte konnten zusammen eine nicht mehr ladbare Raumdatei ergeben. Der Editor prüft vor dem Schreiben die Größe in UTF-8 auch bei Formatwechsel.
- Zwei Browser mit Faltplan, privater Seitenwahl, 360 × 480 Pixeln, 200 Prozent Zoom, unveränderter Figurenposition und Escape geprüft. Separater Fall mit Brief während des Wegs zum Kai und Rückgabe durch die andere Figur aus der Hafenpost bestanden.
- Dokument im Garten der zweiten Testwelt angelegt, sortiert, gespeichert, neu geladen und mit ungespeichertem Text isoliert ausprobiert. Inventardokument im Hafen nach dem Neuladen geprüft. Dieser Test wartete zunächst vergeblich auf die Eingabe, weil die Raumauswahl das Zielformat zurücksetzte. Nach Warten auf die geladene Raum-ID und Auswahl des Fundzustands bestanden.
- Sichtprüfung der separaten Spielkopie mit Hafenpost, Möwe und Faltplan erfolgt. Die menschliche Abnahme steht aus.

## Manuelle Abnahme

1. [Spiel](http://127.0.0.1:54245/) in zwei Fenstern betreten. Mit **Schau an** das kleine Blatt rechts am Regal links neben der großen Tafel öffnen. In einem Fenster weiterblättern, es verkleinern und mit **+** vergrößern. Das andere Fenster bleibt auf der Karte. Mit Escape oder **Schließen** zurückkehren.
2. **Nimm** auf den Brief bei der Möwe rechts anwenden. Im zweiten Fenster den Fund per Rechtsklick lesen. Schließen und mit **Schau an** im Inventar erneut öffnen. Im ersten Fenster den Brief mit links auswählen und auf die Möwenpost klicken. Die Ansicht im zweiten Fenster schließt sich.
3. Brief wieder nehmen, die Tür links anklicken und noch während des Laufens den Brief per Rechtsklick öffnen. Bei Ankunft am Kai schließt sich die Ansicht. Der Brief lässt sich dort wieder öffnen.
4. Im [Editor](http://127.0.0.1:54245/editor.html?worldId=post) bei **Bilddetails** den Faltplan auswählen, Seite zwei ändern, prüfen, speichern und neu laden. Dann den Text erneut ändern und ohne Speichern in der Vorschau mit **Schau an** lesen. Das Spiel zeigt nur den gespeicherten Stand. Beim Objekt `postbox` enthält der Zustand `taken` den Brief.
