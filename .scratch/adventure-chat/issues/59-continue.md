# 59 – Ein Solospiel speichern und fortsetzen

**What to build:** Nach einer bestätigten Handlung lässt sich ein Solospiel auch nach geschlossenem Browser und neu gestartetem Server fortsetzen.

**Blocked by:** [41](41-solo.md).

**Status:** draft

## Acceptance criteria

- [ ] Fortsetzen stellt Welt, Figur, Raum, gültige Position, Objektzustände und daraus abgeleitetes Inventar konsistent wieder her. Eine angefangene Bewegung muss nicht weiterlaufen.
- [ ] Ein beschädigter, fremder oder unpassender Spielstand wird verständlich zurückgewiesen. Ein fehlgeschlagener Speichervorgang erhält den letzten gültigen Stand. Neues Spiel schützt vorhandenen Fortschritt vor versehentlichem Verlust.
- [ ] Der Ablauf bleibt von der Editorvorschau getrennt. Bestehende Welten behalten ihr bisheriges Verhalten.

## Bestätigte Testgrenzen · 30.12.2026

Spiel über die öffentliche Bedienung schließen, Server neu starten und wieder aufnehmen. Negative Fälle für falsche Welt, Inhaltsversion und beschädigte Daten.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 19.

## Vor Umsetzung zu klären

Speicherort, Zuordnung ohne Konten, Anzahl der Plätze, Speicherzeitpunkt und Versionsstrategie. Dauerhafte Gruppenspeicherung separat entscheiden.
