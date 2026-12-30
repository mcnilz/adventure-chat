# 56 – Eigene Musik und Geräusche im Weltpaket verwenden

**What to build:** Autoren ordnen einer weiteren Welt lokale Musikvarianten, Umgebungsgeräusche und Klänge für bestätigte Handlungen zu, ohne den Client für die Welt anzupassen.

**Blocked by:** Keine.

**Status:** ready-for-human

## Acceptance criteria

- [x] Zwei unterschiedliche Pakete können dieselben Raumbezeichnungen mit eigenen Klängen verwenden. Bestehende Referenzmusik und stumme Pakete funktionieren weiter.
- [x] Mixerfreigabe, getrennte Pegel und stummer Betrieb bleiben erhalten. Abgelehnte oder erneut synchronisierte Aktionen erzeugen keine doppelten Effekte. Bei Wiedergabefehlern bleibt das Spiel bedienbar.
- [x] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Öffentlicher Mixer, Paketprüfung, zwei Browser mit Weltwechsel, Wiedereintritt und fehlender Audiofreigabe sowie Hörprobe.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 16.

## Entscheidungen

Lokale PCM-WAV-Dateien bis 8 MiB je Datei. Musik und Umgebung laufen je Raum. Nur bestätigte eigene Handlungen lösen Einzelklänge aus. Der Mixer bleibt freiwillig.

## Umsetzung und Prüfung · 30.12.2026

Die Markierungen bezeichnen die technische Prüfung. Abnahme und Hörprobe sind offen. Terra hat die Editorfelder, getrennte Vorschau und den zugehörigen Browsertest umgesetzt.

- [Weltformat 1.25.0](../../../CONTENT-FORMAT.md#raumklänge-ab-1250) erweitert Räume um das optionale Feld `audio`. Der Schemavergleich mit 1.24.0 zeigt nur Versionsangaben, das Feld und dessen WAV-Pfaddefinition. Additive Minor-Version ohne Änderung an veröffentlichten Schemabündeln oder Referenzfixtures. Keine neuen Abhängigkeiten.
- [Klang der Gezeiten](../../../worlds/chimes/world.yaml) enthält zwei Räume mit eigenen Musikvarianten, Brandung und Signal. Das [Skript](../../../scripts/generate-chimes.mjs) erzeugt alle vier Dateien lokal. Die Bilder stammen aus der Referenzwelt. Die Spitzenwerte liegen zwischen 0,125 und 0,572 der Vollaussteuerung.
- Die 14 Serverfälle in `PackageAudioTests` prüfen Version, Pfade, Objekt- und Aktionsbezug, WAV-Aufbau und Größenlimit. Vier Browserfälle prüfen echte Wiedergabe, Pegel und stummen Betrieb, zwei Teilnehmer, Ablehnung, verzögerte Aktion, erneuten Beitritt, Verbindungsabbruch, Raum- und Weltwechsel sowie verweigerte Wiedergabe.
- `PackageAudioEditorTests` prüft die zweite Welt mit abweichenden Audiodateien, Pfadfehler, Speichern, erneutes Laden und getrennte Wiedergabe eines abweichenden Entwurfs.
- Der Server sendet den Aktionsklang nur der ausführenden Verbindung. Eine abgelaufene Geste löst ihn erst bei erfolgreicher Zustandsübernahme aus. Zustandsabgleiche enthalten keine Klangereignisse. Musik und Umgebung verwenden die Medienwiedergabe des Browsers. Die Referenzmusik bleibt bei ChipCadence.

Typprüfung, Client-Build und vollständige Release-Suite für 56 und 59 bestanden. 396 Serverfälle und 246 Browser- und SignalR-Fälle, keine Auslassungen. Diffprüfung sauber.

## Manuelle Abnahme

1. [Glockenkai](http://127.0.0.1:54256/) in zwei Fenstern betreten. Im Menü **Ton** nur **Soundeffekte** aktivieren. Beide hören die Brandung. **Drücke** auf die Glocke links am Kai gibt zunächst einen Hinweis.
2. **Schau an** auf den Vollmond rechts oben anwenden. Noch einmal **Drücke** auf die Glocke. Nur die handelnde Person hört die Glocke. Mit **Ziehe** zurücksetzen. Nach Wiedereintritt und **Ton aktivieren** darf kein altes Signal erklingen.
3. Musik einschalten und beide Pegel unabhängig regeln. Durch die linke Tür zur Werkstatt gehen. Die zweite Variante beginnt und die Brandung verstummt. Zurück am Kai ist die erste Variante zu hören.
4. Im [Editor der Kopie](http://127.0.0.1:54256/editor.html?worldId=chimes) am Glockenkai unter **Raumklänge** als Musik `assets/audio/gears.wav` eintragen. Im Vorschaumodus **Ton** separat aktivieren und mit dem laufenden Spiel vergleichen. Vorschau beenden, prüfen, speichern und nach Neuladen die Zuordnung kontrollieren.
