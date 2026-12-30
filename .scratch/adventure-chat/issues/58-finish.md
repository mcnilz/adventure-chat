# 58 – Ein Abenteuer beenden und die Welt weiter besuchen

**What to build:** Eine gültige Abschlussaktion führt in eine Schlussfolge mit überspringbarem Abspann. Danach bleiben freigegebene Räume und ein veränderter Schlusszustand spielbar.

**Blocked by:** [41](41-solo.md), [44](44-conditions.md), [53](53-phases.md), [55](55-scenes.md).

**Status:** draft

## Acceptance criteria

- [ ] Zwei Personen lösen den Abschluss nahezu gleichzeitig aus, während eine dritte liest. Die Welt wechselt einmal in die Schlussphase. Eine Person überspringt lokal, eine sieht den Abspann vollständig, die dritte holt ihn nach. Alle erreichen dieselbe begehbare Welt mit Chat. Späterer Eintritt wiederholt keine Abschlusswirkung.
- [ ] Eine wiederholte oder gleichzeitige Abschlussaktion erzeugt keinen zweiten Abschluss. Die letzte Szene kann ohne erneute Wirkung angesehen werden.
- [ ] Ein neues Solospiel beginnt am Anfang. Der abgeschlossene Durchgang anderer Teilnehmer bleibt unverändert. Chat und Navigation sind nach dem Abspann wieder verfügbar.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Browser und SignalR für falsche Lösung, Abschluss, Überspringen, erneuten Eintritt, Nachspiel und Neustart.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 18.

## Vor Umsetzung zu klären

Kennzeichnung abgeschlossener Durchgänge und Bestätigung vor Verlassen des Nachspiels.
