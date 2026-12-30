# 54 – Objekte und Figuren mit Bildfolgen animieren

**What to build:** Eine erfolgreiche Aktion zeigt ein aufklappendes Segel und eine kurze Reaktion der Figur. Beide können aus mehreren Bildern bestehen.

**Blocked by:** Keine.

**Status:** ready-for-human

Lokaler Commit `fb828a9`. Die Abnahme wurde ausdrücklich auf später verschoben.

## Acceptance criteria

- [x] Autoren legen Reihenfolge, Dauer und Endbild fest. Eine abgewiesene Aktion startet die Folge nicht.
- [x] Später Eintretende sehen den gültigen Zustand. Bei erneuter Änderung bleibt kein altes Bild über dem Ziel liegen. Bestehende Positionsübergänge und Gesten bleiben nutzbar.
- [x] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Laden fehlender Bilder und ungültiger Dauern, Browservergleich vor und nach Aktion sowie manueller Sichttest der Zwischenbilder.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 14.

## Entscheidungen

Direkter Auftrag ohne Rückfragen. Ein sichtbarer Übergang kann zwei bis 16 Bilder mit eigenen Zeiten und optional passenden Figurenbildern erhalten. Einmalige Wiedergabe erst nach erfolgreicher Änderung, anschließend gilt das Bild des Zielzustands. Laufende Bewegungen und bestehende Posen der Figur haben Vorrang. Ticket 63 behandelt die Bedienung von Aufnahmen separat.

## Umsetzung und Prüfung

Sol hat das [Weltformat 1.24.0](../../../CONTENT-FORMAT.md#bildfolgen-für-objektübergänge-ab-1240), Serverlogik, Vorschauzustand und Serverfälle umgesetzt. Terra hat die Editorfelder und zwei Browserfälle ergänzt. Die gemeinsame Darstellung in Spiel und Vorschau verwendet dieselbe Zeit für Objekt und Figur. Die [Beispielwelt am Mondkai](../../../worlds/sail/rooms/quay.yaml) enthält fünf [lokal erzeugte Segelbilder](../../../scripts/generate-sail.mjs). Bestehende Figurenbilder und Hafen stammen aus der Referenzwelt.

- Additive Minor-Version durch optionale Felder am Übergang. Ältere Fassungen erlauben keine Bildfolgen. Veröffentlichte Schemata und ältere Referenzfixtures bleiben unverändert. Keine neuen Abhängigkeiten.
- `FrameTransitionTests` prüft unter anderem Bildpfade, Raster, Zeiten, Versionsgrenze, Ablehnung, direkte Nebenwirkung, späteren Beitritt und das Ablösen einer laufenden Folge.
- `SailTests` vergleicht die Canvas-Pixel der drei Zwischenbilder und der drei Posen von Mara mit den PNGs. Zusätzlich geprüft wurden Ablehnung, Endbild, späterer Beitritt und Schließen während der Folge. Sichtprüfung der Browseraufnahmen zeigt das wachsende Segel, die gehobene Hand und die Rückkehr zur stehenden Figur.
- `TransitionFramesEditorTests` prüft eine zweite Welt mit umsortierten Bildern, Speichern, Neuladen und isolierter Vorschau sowie die Zuordnung einer Figur in der Referenzkopie.
- Typprüfung, Client-Build und vollständiger Release-Lauf mit 382 Serverfällen und 233 Browser- und SignalR-Fällen bestanden. Menschliche Abnahme auf später verschoben.

## Manuelle Abnahme

1. [Das Mondsegel](http://127.0.0.1:54254/) betreten. **Öffne** am Rad unten am Mast ausprobieren. Der Hinweis auf den Vollmond erscheint, das Segel bleibt eingerollt.
2. **Schau an** auf den Vollmond rechts oben anwenden. Mit **Öffne** am Rad das Segel setzen. Drei Stellungen mit 1,0 / 1,2 / 1,4 Sekunden und die Handbewegung beobachten. Danach bleibt das Mondzeichen sichtbar und die Figur steht wieder normal.
3. Im zweiten Fenster beitreten und das offene Segel prüfen. **Schließe**, erneut öffnen und noch während der Bewegung schließen. Das Segel muss in beiden Fenstern eingerollt bleiben.
4. Im [Editor der separaten Kopie](http://127.0.0.1:54254/editor.html?worldId=sail) das Mondsegel wählen. Unter **Sichtbare Übergänge** das zweite Bild nach oben schieben und eine Dauer ändern. Prüfen, speichern, neu laden und in der Vorschau erneut den Mond betrachten und das Segel öffnen. Das laufende Spiel behält seinen Zustand.
