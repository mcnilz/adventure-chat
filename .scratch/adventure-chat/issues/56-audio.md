# 56 – Eigene Musik und Geräusche im Weltpaket verwenden

**What to build:** Autoren ordnen einer weiteren Welt lokale Musikvarianten, Umgebungsgeräusche und Klänge für bestätigte Handlungen zu, ohne den Client für die Welt anzupassen.

**Blocked by:** Keine.

**Status:** draft

## Acceptance criteria

- [ ] Zwei unterschiedliche Pakete können dieselben Raumbezeichnungen mit eigenen Klängen verwenden. Bestehende Referenzmusik und stumme Pakete funktionieren weiter.
- [ ] Mixerfreigabe, getrennte Pegel und stummer Betrieb bleiben erhalten. Abgelehnte oder erneut synchronisierte Aktionen erzeugen keine doppelten Effekte. Bei Wiedergabefehlern bleibt das Spiel bedienbar.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Öffentlicher Mixer, Paketprüfung, zwei Browser mit Weltwechsel, Wiedereintritt und fehlender Audiofreigabe sowie Hörprobe.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 16.

## Vor Umsetzung zu klären

Unterstützte lokale Ressourcen, Größenlimits und Reichweite fremder Geräusche unter Beibehaltung der bestehenden Audioentscheidungen.
