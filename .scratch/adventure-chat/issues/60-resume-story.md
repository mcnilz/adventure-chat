# 60 – Eine Geschichte nach einer Pause korrekt fortsetzen

**What to build:** Ein gespeicherter Durchgang öffnet die zuletzt erreichte Handlungsphase einschließlich Belegen, persönlicher Hilfestufe und erreichter Schlussfassung.

**Blocked by:** [48](48-dialogue-actions.md), [52](52-hints.md), [53](53-phases.md), [58](58-finish.md), [59](59-continue.md), [62](62-timed-actions.md), [63](63-frame-playback.md).

**Status:** draft

## Acceptance criteria

- [ ] Beim Fortsetzen bleiben vorgelegte Belege von bloß gefundenen unterscheidbar. Geräte behalten Einstellungen, eingelegte Gegenstände und abgeschlossene Aufnahmen. Eine unterbrochene Vormerkung darf weder verloren gehen noch doppelt wirken. Die gemeinsame Prüfung mit [62](62-timed-actions.md) und [63](63-frame-playback.md) erfolgt in [61](61-sample.md).
- [ ] Nach Abgabe eines Gegenstands bleiben seine Belege erhalten. Eine gelöste Spur öffnet sich nicht erneut. Ein Abschluss bleibt nach dem Neustart abgeschlossen.
- [ ] Eine unterbrochene Szene lässt sich nachholen. Bereits bestätigte Wirkungen werden weder verloren noch erneut ausgeführt. Vorübergehende Ansichten dürfen geschlossen starten.
- [ ] Der Ablauf bleibt von der Editorvorschau getrennt. Bestehende Welten behalten ihr bisheriges Verhalten.

## Bestätigte Testgrenzen · 30.12.2026

Browser und echter Serverneustart nach einem Fund, während einer Szene und im Nachspiel. Vergleich mit einem ununterbrochenen Soloweg.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 20.

## Vor Umsetzung zu klären

Welche Lesepositionen persönlich gespeichert werden und wie ältere Spielstände ohne Geschichtenfelder behandelt werden.
