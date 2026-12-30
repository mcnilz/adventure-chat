# 54 – Objekte und Figuren mit Bildfolgen animieren

**What to build:** Eine erfolgreiche Aktion zeigt ein aufklappendes Segel und eine kurze Reaktion der Figur. Beide können aus mehreren Bildern bestehen.

**Blocked by:** Keine.

**Status:** draft

## Acceptance criteria

- [ ] Autoren legen Reihenfolge, Dauer und Endbild fest. Eine abgewiesene Aktion startet die Folge nicht.
- [ ] Später Eintretende sehen den gültigen Zustand. Bei erneuter Änderung bleibt kein altes Bild über dem Ziel liegen. Bestehende Positionsübergänge und Gesten bleiben nutzbar.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Laden fehlender Bilder und ungültiger Dauern, Browservergleich vor und nach Aktion sowie manueller Sichttest der Zwischenbilder.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 14.

## Vor Umsetzung zu klären

Grenzen für Bildanzahl, Wiederholung und Zusammenspiel mit vorhandenen Posen.
