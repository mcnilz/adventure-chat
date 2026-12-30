# 50 – Schalter kombinieren und Anzeigen ablesen

**What to build:** Ein Spieler stellt mehrere Schalter ein, sieht den resultierenden Wert und bestätigt eine Lösung. Autoren können auch beschriftete Raststellungen vorgeben.

**Blocked by:** [44](44-conditions.md), [49](49-devices.md).

**Status:** draft

## Acceptance criteria

- [ ] Direktes Bestätigen bleibt unabhängig von der optionalen Vormerkung aus [62](62-timed-actions.md) möglich. Auch eine vor dem Öffnen eingestellte Kombination bleibt erhalten. Die Freigabe allein ersetzt die abschließende Bestätigung nicht.
- [ ] Eine Lastgrenze weist den dritten Verbraucher zurück, ohne die ersten zwei abzuschalten. Eine andere Tafel zeigt die Summe markierter Gewichte und erlaubt gefahrlose Korrekturen.
- [ ] Eine Stellung bleibt bei Raumwechsel bestehen. Ändert jemand die Summe vor Bestätigung, sieht der Bediener den neuen Wert und muss erneut bestätigen. Die richtige Einstellung funktioniert ohne zuvor gelesene Lösung.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Inhaltsprüfung für ungültige Werte. Echter Server und zwei Browser für Grenzen, alle Beispielkombinationen, Wiederholung und veraltete Bestätigung.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 10.

## Vor Umsetzung zu klären

Begrenzte Summen, Auswahlwerte und Vergleiche ohne freie Formeln. Tabellen und Größenlimits festlegen.
