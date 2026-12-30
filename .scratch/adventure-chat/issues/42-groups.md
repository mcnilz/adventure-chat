# 42 – Eine neue gemeinsame Partie beginnen

**What to build:** Eine Gruppe beginnt eine eigene Partie und lässt gezielt weitere Personen mitspielen.

**Blocked by:** [41](41-solo.md).

**Status:** draft

## Acceptance criteria

- [ ] Eine zweite Person tritt später bei und sieht das bereits verteilte Werkzeug. Ein anderer Durchgang derselben Welt bleibt unberührt.
- [ ] Ein Gruppenmitglied kann eine neue Partie starten, ohne die bisherige Gruppe zurückzusetzen. Eine ungültige oder abgelaufene Einladung führt sicher zur Auswahl zurück.
- [ ] Der Ablauf bleibt von der Editorvorschau getrennt. Bestehende Welten behalten ihr bisheriges Verhalten.

## Bestätigte Testgrenzen · 30.12.2026

Drei Browser, zwei Gruppen, gemeinsame Übergabe, Wiedereintritt und ungültiger Beitritt über den Server.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 2.

## Vor Umsetzung zu klären

Wie Beitritt und Ende der Gruppe ohne Benutzerkonten bedient werden.
