# 57 – Ton mit Szenen und Phasen wechseln

**What to build:** Ein Phasenwechsel wechselt die musikalische Variante. Ein Geräusch begleitet einen bestimmten Bildwechsel einer Szene.

**Blocked by:** [53](53-phases.md), [55](55-scenes.md), [56](56-audio.md).

**Status:** draft

## Acceptance criteria

- [ ] Ein Vorhang hebt sich mit einem Geräusch. Bei lokalem Überspringen verstummt der Szenenton und die passende Raummusik läuft weiter.
- [ ] Ein späterer Eintritt verwendet die aktuelle Variante. Stumme Wiedergabe verändert weder Dauer noch Bedienbarkeit.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Öffentlicher Mixer und Browser vergleichen vollständigen Ablauf, Überspringen, fehlende Tonfreigabe und erneuten Eintritt. Hörprobe für Übergänge.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 17.

## Vor Umsetzung zu klären

Vorrang von Raum, Phase und Szene sowie Verhalten bei ausklingenden Effekten.
