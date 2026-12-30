# 44 – Aktionen mit mehreren Voraussetzungen ausführen

**What to build:** Eine Schleuse öffnet sich erst nach einer Entdeckung und den passenden Stellungen zweier Ventile in verschiedenen Räumen.

**Blocked by:** [43](43-discoveries.md).

**Status:** draft

## Acceptance criteria

- [ ] Alle nötigen Bedingungen und ausdrücklich alternative Wege werden unabhängig von der Lösungsreihenfolge geprüft. Bei Ablehnung erklärt der erste passende Hinweis das Hindernis.
- [ ] Der Server prüft unmittelbar bei Ausführung. Änderungen, Verbrauch und gegebenenfalls neue Erkenntnisse erfolgen gemeinsam oder gar nicht. Keine Wirkung löst automatisch weitere Aktionen aus.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Öffentlicher Weltlader für ungültige Verweise. Browser und SignalR für vertauschte Reihenfolge, Alternative, veraltete Eingabe und gleichzeitige Bedienung.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 4.

## Vor Umsetzung zu klären

Begrenzte Kombinationen aus Objektzustand, Fund und Erkenntnis sowie Priorität mehrerer Ablehnungen.
