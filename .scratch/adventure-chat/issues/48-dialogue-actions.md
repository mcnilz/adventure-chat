# 48 – Mit einer Gesprächsentscheidung die Welt verändern

**What to build:** Eine vorgelegte Urkunde öffnet eine Rückfrage. Erst eine begründete Antwort veranlasst die Wache, einen Durchgang freizugeben.

**Blocked by:** [44](44-conditions.md), [47](47-dialogue.md).

**Status:** draft

## Acceptance criteria

- [ ] Eine Erkenntnis aus einem anderen Raum kann eine Option einblenden. Bei Abbruch bleibt die Urkunde verfügbar. Ein zweiter Lösungsweg darf dasselbe Ergebnis erreichen.
- [ ] Eine inzwischen ungültige Antwort verbraucht nichts. Gleichzeitige Entscheidungen wirken höchstens einmal. Erneutes Ansprechen zeigt das passende Folgethema.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Zwei Browser und SignalR für fremde Änderung während des Gesprächs, gefälschte Auswahl, erneutes Vorlegen und gesperrten Ausgang.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 8.

## Vor Umsetzung zu klären

Welche direkten Wirkungen pro Auswahl zulässig sind und wie eine Übergabe ein Gespräch eröffnet.
