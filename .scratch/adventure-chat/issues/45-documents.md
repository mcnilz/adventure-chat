# 45 – Dokumente lesen und wieder öffnen

**What to build:** Spieler lesen mehrseitige Texte und Grafiken an einem Ort oder aus dem Inventar, ohne die Figur zu versetzen.

**Blocked by:** Keine.

**Status:** draft

## Acceptance criteria

- [ ] Ein Faltplan und ein Brief lassen sich vergrößern, blättern und schließen. Text bleibt auch in kleinem Spielfenster lesbar.
- [ ] Blättern bleibt privat. Schließen stellt die Spielbedienung wieder her. Raumwechsel und der Verlust eines nur vorübergehend verfügbaren Funds schließen die Ansicht sauber.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Weltlader bei fehlendem Bild und ungültiger Seite. Browser mit zwei Lesern, Größenwechsel und Escape.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 5.

## Vor Umsetzung zu klären

Umfang von Textgestaltung und Zoom. Dauerhaft archivierte Belege folgen im Journal.
