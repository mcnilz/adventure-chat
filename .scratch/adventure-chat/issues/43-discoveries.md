# 43 – Entdeckungen beim Untersuchen festhalten

**What to build:** Autoren können einem untersuchbaren Detail eine benannte Erkenntnis zuordnen. Wer ein Wappen betrachtet, erkennt es beim nächsten Besuch wieder.

**Blocked by:** Keine.

**Status:** draft

## Acceptance criteria

- [ ] Eine ausdrückliche Untersuchung liefert einen geänderten Folgetext. Vorbeilaufen, Mauszeiger und Vorschau lösen im Spiel nichts aus.
- [ ] Wiederholen und gleichzeitiges Untersuchen liefern dieselbe Erkenntnis nur einmal. Die Gruppe kennt sie auch nach einem Raumwechsel. Unbekannte Ziele werden abgewiesen.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Weltlader, Browser mit zwei Besuchern und SignalR einschließlich falschem Raum und Wiederholung.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 3.

## Vor Umsetzung zu klären

Welche Untersuchungsziele zuerst unterstützt werden und wie sie sich von den bisherigen rein privaten Bilddetails unterscheiden.
