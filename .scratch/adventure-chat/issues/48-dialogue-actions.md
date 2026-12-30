# 48 – Mit einer Gesprächsentscheidung die Welt verändern

**What to build:** Eine vorgelegte Urkunde öffnet eine Rückfrage. Erst eine begründete Antwort veranlasst die Wache, einen Durchgang freizugeben.

**Blocked by:** [44](44-conditions.md), [46](46-image-details.md), [47](47-dialogue.md).

**Status:** draft

## Acceptance criteria

- [ ] Eine vorgelegte Urkunde öffnet die Bildauswahl aus [46](46-image-details.md). Ein falsches Motiv löst einen Kommentar aus und lässt das Bild offen. Abbrechen und erneut vorlegen bleibt möglich. Erst die richtige Stelle setzt das Gespräch fort und öffnet den entfernten Durchgang einmal. Der Beleg bleibt verfügbar.
- [ ] Der gemeinsame Fund allein informiert keine Figur. Erst die tatsächliche Vorlage setzt die für diese Figur vorgesehene Erkenntnis. Eine andere Figur weiß dadurch nichts davon. Beide Spieler können ihren laufenden Text zu Ende lesen. Vor jeder neuen Antwort oder Übergabe prüft der Server Wissen und Geräte- oder Objektzustand erneut.
- [ ] Eine Erkenntnis aus einem anderen Raum kann eine Option einblenden. Bei Abbruch bleibt die Urkunde verfügbar. Ein zweiter Lösungsweg darf dasselbe Ergebnis erreichen.
- [ ] Eine inzwischen ungültige Antwort verbraucht nichts. Gleichzeitige Entscheidungen wirken höchstens einmal. Erneutes Ansprechen zeigt das passende Folgethema.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Zwei Browser und SignalR für fremde Änderung während des Gesprächs, gefälschte Auswahl, erneutes Vorlegen und gesperrten Ausgang.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 8.

## Vor Umsetzung zu klären

Welche direkten Wirkungen pro Auswahl zulässig sind und wie eine Übergabe ein Gespräch eröffnet.
