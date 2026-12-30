# 62 – Geräteaktionen für das nächste Zeitfenster vormerken

**What to build:** Eine Gärtnerin stellt eine Wassermenge ein. Ein Druck auf die Taste merkt die Menge für die nächste Pumpenpause vor. Wer während der Pause drückt, nutzt dieselbe Pause. Niemand muss einen Zeitpunkt treffen. Die Welt legt den wiederkehrenden Rhythmus, das Zeitfenster und die direkten Ergebnisse fest.

**Blocked by:** [50](50-controls.md).

**Status:** draft

## Acceptance criteria

- [ ] Das Gerät zeigt den laufenden Zyklus und die Pause. Der Server prüft Voraussetzungen und bestätigten Wert. Bei geänderter Anzeige verlangt er erneut Zustimmung. Eine unzulässige Eingabe erzeugt keinen Auftrag.
- [ ] Nach Annahme sehen alle im Durchgang die vorgemerkte Menge. Bis zur Ausführung bleiben Einstellung und Auslöser gesperrt. Doppelklick, konkurrierende und verspätet wiederholte Eingaben lösen keinen zweiten Auftrag aus.
- [ ] Der Server führt den Auftrag genau einmal beim nächsten offenen Fenster aus, auch nach Schließen der Ansicht, Raumwechsel oder Trennung der auslösenden Person im laufenden Durchgang. Später Hinzukommende sehen den aktuellen Stand. Andere Durchgänge bleiben unabhängig.
- [ ] Bei einer falschen Menge bleibt der Wert zum Vergleich sichtbar, die Folge wiederholt sich und die Bedienung wird frei. Bei Erfolg tritt die festgelegte Wirkung einmal ein. Ein neuer Versuch nach einem Fehler bleibt möglich.
- [ ] Autoren können in einer zweiten Welt andere Werte und Zeitfenster festlegen, validieren, speichern, erneut öffnen und isoliert ausprobieren. Ungültige Dauern, unerreichbare Fenster und unbekannte Ziele werden abgewiesen. Keine frei programmierbaren Timer oder Aktionsketten.

## Vorgeschlagene Prüfungen

Mit zwei Browsern und echten SignalR-Kommandos während des Zyklus und im offenen Fenster bestätigen. In getrennten Läufen vor der Ausführung die Ansicht schließen, den Raum wechseln und die Verbindung trennen. Sichtbare Zustände und einmalige Wirkung prüfen, auch bei Konkurrenz und erneutem Eintritt. Für das Fenster großzügige Testdauern wählen. Paket und Editor gemäß [Epic 40](40-adventure-epic.md), User Story 22, prüfen.

## Vor Umsetzung zu klären

Zeitgrenzen und Dauerlimits festlegen. Festlegen, wie sich Änderungen an der Versorgung während einer Vormerkung auswirken. Die Wiederaufnahme nach einem Serverneustart wird zusammen mit [60](60-resume-story.md) in [61](61-sample.md) geprüft.
