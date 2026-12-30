# 53 – Räume mit dem Handlungsfortschritt verändern

**What to build:** Nach zwei unabhängig erfüllbaren Aufgaben wechseln mehrere Räume gemeinsam ihre Darstellung. Ein Festplatz erhält etwa Beleuchtung, andere Details und eine neue Position des Gastgebers.

**Blocked by:** [44](44-conditions.md).

**Status:** draft

## Acceptance criteria

- [ ] Beim Phasenwechsel bleibt ein gerade gelesenes Dokument bis zum Schließen lesbar. Danach gilt die aktuelle Raumfassung. Ein altes Bedienziel lässt sich aus der privaten Ansicht heraus nicht mehr auslösen.
- [ ] Beide Reihenfolgen führen zur gleichen Phase. Ein Besucher im Nebenraum und ein später eintretender Spieler sehen die dazu passende Fassung.
- [ ] Unveränderte Räume bleiben nutzbar. Spieler werden weder versetzt noch eingeschlossen. Nicht mehr sichtbare Ziele nehmen keine Aktionen an. Veraltete Gespräche enden nachvollziehbar.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Weltlader für widersprüchliche Varianten, Browser in zwei Räumen und SignalR für Übergang während der Bedienung.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 13.

## Vor Umsetzung zu klären

Regel für konkurrierende Phasen und sichere Positionen. Zunächst gemeinsame Geometrie beibehalten.
