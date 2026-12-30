# 47 – Mehrstufige Gespräche führen

**What to build:** Eine Figur spricht mehrere Zeilen im Wechsel mit dem Spieler. Antworten führen zu Unterthemen, Rückfragen und einem klaren Gesprächsende.

**Blocked by:** Keine.

**Status:** draft

## Acceptance criteria

- [ ] Ein Reisender kann nach einem Weg fragen, zum Ausgangsthema zurückkehren und ein weiteres Thema wählen. Auch längere Gespräche bleiben übersichtlich.
- [ ] Zwei Besucher sprechen unabhängig. Verlassen, Abbruch und Wiederansprache blockieren keine Figur. Bisherige Frage-Antwort-Dialoge laufen unverändert.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Inhaltsprüfung auf unbekannte Ziele und ununterbrechbare automatische Schleifen. Zwei Browser prüfen Sprecherwechsel, Rücksprung und Abbruch.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 7.

## Vor Umsetzung zu klären

Einstieg bei Wiederansprache, Umfang je Auswahl und Bedienung längerer Texte.
