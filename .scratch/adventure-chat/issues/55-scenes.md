# 55 – Eine Szene am Einstieg und nach einem Fund ansehen

**What to build:** Eine kurze inszenierte Folge kombiniert Bilder, Sprecherwechsel, Pausen, Weiterklicken, Animation und Überblendung beim Einstieg oder nach einer Entdeckung.

**Blocked by:** [43](43-discoveries.md), [54](54-animation.md).

**Status:** draft

## Acceptance criteria

- [ ] Wer beim Auslösen ein Dokument liest, kann es in Ruhe schließen und die Szene dann von Anfang an sehen. Die Gruppe wartet nicht. Im Register lässt sich die Szene ohne erneute Wirkung nachlesen. Die gemeinsame Prüfung mit dem Journal erfolgt in [61](61-sample.md).
- [ ] Ein auslösender Fund wird genau einmal bestätigt. Überspringen und vollständiges Ansehen führen zum gleichen fachlichen Ergebnis. Spielaktionen unter der Szene werden unterbunden.
- [ ] Überspringen wirkt lokal. Eine beschäftigte Person kann die Folge später ansehen. Wiederholung, späterer Einstieg oder Verbindungsabbruch lösen keine doppelte Wirkung aus.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Browser für zwei Zuschauer, Abbruch, Wiederholung und Rückkehr zur Steuerung. Inhaltsprüfung für fehlende Bilder und ungültige Schritte.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 15.

## Vor Umsetzung zu klären

Priorität bei offener Ansicht, Nachholen und Grenzen der linearen Folge. Kein ausführbares Skript.
