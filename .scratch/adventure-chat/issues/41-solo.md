# 41 – Eigenen Solodurchgang starten

**What to build:** Eine Welt kann den Einstieg ins Solospiel anbieten und vorauswählen. Zwei Personen beginnen unabhängig voneinander am selben Start-Spawn.

**Blocked by:** Keine.

**Status:** draft

## Acceptance criteria

- [ ] Eine Person nimmt den letzten Pinsel. In der zweiten Partie liegt er weiter da. Bewegung, Chat, NPCs und Fortschritt bleiben getrennt.
- [ ] Ein erneuter Einstieg während des laufenden Durchgangs stellt die richtige Zuordnung wieder her. Eine fremde Durchgangs-ID allein gestattet keinen Beitritt. Bisherige Chatwelten behalten ihren Einstieg.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Zwei Browser, echte Beitritte, Raumwechsel, Verbindungsabbruch und abgewiesener Fremdzugriff über SignalR.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 1.

## Vor Umsetzung zu klären

Bindung und Lebensdauer des flüchtigen Durchgangs sowie Verhalten bei zwei Tabs. Speichern folgt separat.
