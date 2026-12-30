# 46 – Bildbereiche vergleichen und untersuchen

**What to build:** Ein Spieler wählt im vergrößerten Bild beschriftete Ausschnitte aus und vergleicht zwei Darstellungen miteinander.

**Blocked by:** [45](45-documents.md), [43](43-discoveries.md).

**Status:** draft

## Acceptance criteria

- [ ] Beschriftete Bereiche sind per Klick, Touch, Tab und Eingabetaste sowie über eine gleichwertige Bildbeschreibung erreichbar. Nach einer falschen Auswahl bleibt das Bild offen. Zurück und erneutes Öffnen funktionieren auch nach einem Fehlversuch.
- [ ] Auf einem Wandteppich können drei große Regionen untersucht werden. Nur die übereinstimmende Webmarke führt zur vorgesehenen Entdeckung.
- [ ] Ein Fehlversuch gibt einen passenden Kommentar. Zoom und Größenänderungen verschieben die Trefferflächen nicht. Andere dürfen unabhängig weiterlesen.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Browser mit verschiedenen Bildgrößen, erneutem Öffnen und falschem Ausschnitt. Inhaltsprüfung für ungültige Bildbereiche.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 6.

## Vor Umsetzung zu klären

Nebeneinander oder Umschalten für den Vergleich und Grenzen überlappender Flächen.
