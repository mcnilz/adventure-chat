# 39 – Adaptive Musik und Geräusche mit ChipCadence

## What to build
Freigegeben am 20.12.2026 nach dem Abschluss der Randausgänge (Basis db019ef). Eigener maritimer Soundtrack für die sieben Räume der Referenzwelt. Lokale, optionale Audiowiedergabe im Spiel mit getrennten Einstellungen. Kein Audiochat, Musikeditor oder neuer Serverdienst.

## Blocked by
Keine. Der vorausgehende Chat hat seine Änderungen committed.

## Status
ready-for-human · 20.12.2026 · Umsetzung `d94b3b7`. Menschliche Abnahme ausstehend.

## Acceptance criteria
- [x] Geprüftes MIT-Release 0.2.0 über feste GitHub-URL mit Lockfile, Restore ohne Skripte und Clientbuild für ES-Module, Import Map, Worklet, Lizenz und Musik. Nach Nutzerkorrektur vom 20.12. kein Archiv im Repository.
- [x] Eigene Instrumente und Varianten im YAML-Format 1.1.0, gemeinsamer Puls und Leitmotiv, Layer, Marker, Überleitungen, taktgenaue Szenenwechsel, Einschübe und Schleifen.
- [x] Ein Audioplayer pro Client mit Wiedergabe nach Benutzerinteraktion. Letzter bestätigter Raum gewinnt. Keine Wiederholung durch Snapshot, Wiederverbindung oder fremden Raumwechsel. Nur bestätigte Geräusche und musikalische Ereignisse.
- [x] Tastaturbedienbare Spielleiste mit zwei Schaltern und Pegeln, lokaler Speicherung und Ressourcenfreigabe. Fehler und Welten ohne Audio lassen das Spiel benutzbar.
- [x] CLI, WAV-Proben, Builds, Tests, zwei Reviews, Autorenanleitung, lokaler Commit und Spielkopie mit Höranleitung.

## Testgrenzen
Die freigegebenen CLI- und Inhaltsprüfungen decken Validierung, Inspektion, Bundle und Rendern ab. Browser, öffentliche ChipCadence-API und echte Spielkommandos prüfen Spielereignisse, Raumfolge, AudioWorklet, Fehler und Einstellungen. Keine privaten Testzugriffe. Klang, Balance und Langzeiteindruck bleiben Hörabnahme.

## Umsetzung und Belege

- [Anleitung und Versionsprüfung](../../../docs/audio.md) mit Abhängigkeitsbaum, Lizenz, Build, Varianten, Effekten, Update und Hörproben. SHA-256 des Downloads mit der Vorgabe und SHA-512 derselben Bytes mit dem Lockfile verglichen. Nach Nutzerkorrektur das temporäre Archiv entfernt. Die feste GitHub-URL steht in Manifest und Lockfile. npm 12.2.3 wies den ersten Versuch mit EALLOWREMOTE ab. Nur die projektlokale `.npmrc` erlaubt direkte URL-Abhängigkeiten. `npm ci --ignore-scripts` mit leerem Cache und mit Standardcache erfolgreich, jeweils keine gemeldeten Schwachstellen. Globale Einstellung weiter `none`.
- Welt-ID und exakte Inhaltsversion aus dem HTTP-Katalog wählen den Client-Soundtrack. Keine Änderung an Weltdateien, veröffentlichter Semantik, Schemas, Fixtures oder SignalR. Weltformat 1.16.0 und Inhalt 6.0.1 bleiben erhalten. Auch die ältere Referenzwelt mit derselben ID startet ohne Audiozugriffe.
- „Lanterns from the Tide“ mit sieben Szenen, 24 Taktmarkern, sieben Überleitungen, drei eintaktigen Einschüben, 13 Effekten und 15 Instrumenten. Die öffentliche CLI validiert, inspiziert, bündelt und rendert Partitur und Effekte. 18 Node-Tests bestanden. Die sieben Szenen rendern in Stereo bei 48 kHz mit Spitzen zwischen 0,311 und 0,442. Die 84-sekündige Runde durch alle Räume erreicht 0,504. Bei den geprüften Renderings kein Übersteuern und kein Stimmenverlust. Belege in `.scratch/adventure-chat/evidence/39/audio`.
- Rot-Grün-Beispiele waren die fehlende Inhaltsversion im Weltkatalog, nicht auflösbare ES-Module, fehlende Musikdateien und Geräusche, fehlende Klingel beim eigenen Erfolg und der Fokus nach Escape. Die erste Fassung der Bedienelemente entstand vor ihrem isolierten Test. Danach wurde der Test auf Bedienung im echten Spiel umgestellt.
- Sol komponierte die Partitur und die erste Effektpalette. Terra lieferte die erste Bedienung. Im getrennten Spezifikationsreview fand Terra den fehlenden Sitzton nach einer Annäherung. Sol meldete im Standardsreview außerdem die Verwechslung mit dem Schieben, die Belastung durch schnelle UI-Klicks und die Escape-Weitergabe. Die bestätigte eigene Sitzpose löst nun einmal einen eigenen Effekt aus. Escape bleibt im offenen Menü, schnelle Bestätigungstöne werden begrenzt. Die Nachprüfung fand zusätzlich die Reihenfolge von Diagnose und Fehlerstatus beim laufenden Worklet. Die Freigabe reagiert auf den Fehlerstatus.

### Nachprüfung

Typcheck, Clientbuild und Release-Serverbuild nach der Umstellung auf GitHub bestanden. Die 15 gezielten Browserfälle nach den ersten Reviewkorrekturen bestanden. Im anschließenden Lauf mit Figurenaktionen bestanden zunächst 19 von 20 Fällen. Ein mit `dispatchEvent` künstlich versendetes Ereignis erreichte den Fehlerhandler nicht. Der Test ruft jetzt den öffentlichen Web-Audio-Handler `onprocessorerror` mit einem ErrorEvent auf. Er prüft die deaktivierten Regler, das Schließen des Audiokontexts und den noch verfügbaren Chat. Einzeln und im letzten Release-Lauf bestanden alle 20 Fälle (16 Audio- und vier Figurenprüfungen, `TestResults/audio39/verified.trx`). Sol hat die Fehlerbehandlung anschließend erneut geprüft. Beide Reviewachsen ohne offene Befunde. Die Simulation deckt keinen physischen Geräteausfall ab.

Der vollständige Release-Lauf bestand mit 273 Server- und 180 Chromium-Fällen (`TestResults/audio39/audio39_*.trx`). Er startete vor Abschluss der Reviewkorrekturen. Der separate Release-Nachtest enthält vier weitere Fälle. Über beide Läufe sind 457 verschiedene Fälle grün. Die Änderungen an drei von der Suite erzeugten älteren Belegbildern wurden zurückgenommen. Diffprüfung ohne Befund. Keine Änderungen unter `schemas`, `worlds` oder `tests/Fixtures`.

## Manuelle Abnahme

[Die lokale Spielkopie öffnen](http://127.0.0.1:53819/). Die Kopie liegt unter `.scratch/adventure-chat/evidence/39/game`, beim Start PID 100964. Nur auf Loopback, Spielmodus mit eigener Referenzwelt. Alle 121 HTML-, CSS-, JavaScript- und Textdateien stimmen bytegenau mit dem Clientbuild überein. Chromium hat die Lounge betreten und nach Aktivierung ein Worklet und ein messbares Signal nachgewiesen. Keine externen Seitenanfragen oder Seitenfehler beobachtet. Die Prüfsitzung hat die Welt ohne Rätseländerungen wieder verlassen. Lokale Hörprobe in `.scratch/adventure-chat/evidence/39/audio/tour.wav`.

1. In die Referenzwelt eintreten. Unter **Ton** mit geringer Musiklautstärke beginnen. Effekte separat aktivieren und die Lounge-Klingel drücken. Zum Vergleich Musik ausschalten, dann wieder einblenden. Bei Neuladen bleiben beide Pegel gespeichert. Erst nach erneutem Aktivieren darf Ton beginnen.
2. An der geschlossenen Kapitänstruhe **Ziehen → Drücken → Ziehen → Öffnen** wählen. Nach dem Riegel soll ein kurzer musikalischer Fund folgen. Im zweiten Fenster bleibt die Änderung sichtbar, die Fanfare lokal.
3. Rechts in den Garten gehen. Am Futterkasten **Ziehen → Öffnen → Öffnen** wählen. Auf Papier und Einwurf beim Brief achten. Am Gartenbogen die Werkstatttür schließen und öffnen. In der Werkstatt den Stuhl ziehen und benutzen. Am Schalter das Hafengitter bewegen.
4. Über den Waldweg, Hügelpfad und Talblick zum Kai gehen. Auf gemeinsame Melodie, Änderungen der Instrumente und eintaktige Überleitungen achten. Auch direkt wieder zurücklaufen. Das letzte bestätigte Raumziel muss gewinnen. Einen Raum mindestens 45 Sekunden lang hören.
5. Am Nebelhorn **Öffnen → Ziehen → Drücken → Ziehen → Ziehen → Drücken**. Erst kurz, dann lang. Die Regatta beginnt mit dem Licht am Turm und einem musikalischen Einschub. Über das Gitter in die Werkstatt zurückkehren.
6. Im Gespräch mit Nela **Ton** per Tastatur öffnen und mit Escape schließen. Das Gespräch bleibt bestehen. Raumchat und Weltwechsel prüfen.

**Hörgrenze** Technisch geprüft wurden Audiosignal, Pegel, Zeitraster, Schleifen, Mixer und Ereignisse. Keine eigene akustische Beurteilung über Lautsprecher oder Kopfhörer. Die menschliche Hör- und Spielabnahme steht aus.
