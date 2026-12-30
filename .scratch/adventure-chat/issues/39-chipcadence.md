# 39 – Adaptive Musik und Geräusche mit ChipCadence

## What to build
Freigegeben am 20.12.2026 nach dem Abschluss der Randausgänge (Basis db019ef). Eigener maritimer Soundtrack für die sieben Räume der Referenzwelt. Lokale, optionale Audiowiedergabe im Spiel mit getrennten Einstellungen. Kein Audiochat, Musikeditor oder neuer Serverdienst.

## Blocked by
Keine. Der vorausgehende Chat hat seine Änderungen committed.

## Status
done · ChipCadence 0.3.1 integriert.

Am 30.12.2026 bestätigte der Benutzer nach seinem Spieltest die Abnahme aller umgesetzten Tickets mit „Alles umgesetzte“.

## ChipCadence 0.3.1 vom 22.12.2026

Auf Benutzerwunsch die [Release-Datei](../../../docs/audio.md#chipcadence-aktualisieren) in Manifest und Lockfile festgeschrieben und die Versionsprüfung in Chromium aktualisiert. Der Patch optimiert Synthese, Mixer und die Übermittlung von Effekten an das laufende Worklet. Die öffentliche Schnittstelle und das Musikformat 1.1.0 bleiben kompatibel. Keine Änderung an der Spielsteuerung, den Klangquellen, am Weltformat 1.16.0 oder am Referenzinhalt 6.1.0. Die Paketprüfung bestätigt die MIT-Lizenz, unveränderte Node-Anforderungen und keine zusätzlichen Abhängigkeiten oder Installationsskripte.

Die SHA-256-Summe des Downloads stimmt mit den Release-Metadaten überein, SHA-512 mit dem Lockfile. Nach einem Verbindungsabbruch beim npm-Download das geprüfte Archiv dem npm-Cache hinzugefügt. Offline-Restore mit deaktivierten Installationsskripten, Typcheck, Clientbuild, alle 31 Node-Audiotests und CLI-Prüfungen bestanden. Alle 33 WAV-Dateien in `.scratch/adventure-chat/evidence/39/chip031/` sind bytegleich mit den Proben von 0.3.0 in `chip03/`.

Ein frischer Restore in einer separaten Kopie scheiterte zunächst ebenfalls mit `ECONNRESET`. Mit Windows-Stammzertifikaten, IPv4-Vorrang und seriellen Downloads gelang er. Der abschließende Versuch mit leerem Cache und unveränderten npm-Netzwerkeinstellungen bestand ebenfalls. Keine Änderung der npm-Konfiguration.

Die separate Spielkopie enthält alle 20 JavaScript-Module und die Lizenz bytegleich zum installierten Paket. Chromium bestätigte Version 0.3.1, einen Audiokontext und Signale für Schritte, Pendel und Musik beim Gang von der Lounge über den Garten zum Waldweg. Im Worklet-Test bei 44,1 und 48 kHz starteten je 63 Schritte, 30 Pendelschläge und eine Klingel. Maximal drei gleichzeitige Effekte, am Ende keiner. Keine Diagnosefehler.

Lokaler Commit `b3677e4`. Im Release-Lauf bestanden alle 273 Serverfälle und die 24 gezielten Chromium-Audiofälle (`TestResults/chip031/*.trx`). Die übrigen Browserfälle wurden für dieses Update nicht ausgeführt. Eigenprüfung von Paket, Funktion und Diff ohne offenen Befund. Die Hörabnahme war zu diesem Zeitpunkt offen.

## ChipCadence 0.3.0 vom 20.12.2026

Commit `5290568` setzt das [Handoff](../../../docs/chipcadence-handoff.md) im Spiel um. Schritte und Pendeluhr verwenden jetzt `playSfx` mit 0,1 Sekunden Nachlauf. Objektgeräusche behalten den Standardnachlauf. Der eigene PCM-Puffer, die zusätzlichen Quellen und der getrennte Lautstärkeknoten entfallen. Kein Eingriff in Spielwelt, Autorenformat 1.16.0, Referenzinhalt 6.1.0 oder Klangquellen. Die [Paketprüfung](../../../docs/audio.md) umfasst Release-Prüfsummen, Lizenz, Abhängigkeiten und Skripte. Restore ohne Installationsskripte, Typcheck, Clientbuild und alle 31 Node-Audiofälle bestanden.

Sol und Terra haben die Umstellung geprüft. Ein zusätzlicher Test zeigte, dass Schritte einen pausierten Audiokontext reaktivierten. Das Spiel prüft vor der Wiedergabe wieder dessen Zustand. Eine zunächst zu enge Begrenzung verschluckte beim Vorbeigehen einen Pendelschlag. Das Spiel zählt nun gleichzeitige Schritte und Pendelschläge pro Bild zusammen und hält nach dem zuletzt gemeldeten Stand einen der vier Plätze für Aktionen frei. Der Player meldet die Belegung asynchron. Für beliebig schnelle Aktionsfolgen ist der freie Platz daher nicht garantiert.

Alle 24 Audiofälle in Chromium bestanden nach der Korrektur (`TestResults/chip03/final.trx`). Weitere 273 Serverfälle und sechs gezielte Browserfälle zu Referenzwelt, Werkstatt und Weltwahl bestanden vor der letzten Anpassung der Effektbegrenzung (`TestResults/chip03/regression*.trx`). Kein erneuter vollständiger Browserlauf.

Die [Spielkopie](http://127.0.0.1:53820/) liefert 0.3.0 aus. Chromium bestätigte den Wechsel von der Lounge über den Garten zum Waldweg mit einem Audiokontext und messbaren Signalen für Schritte, Pendel und Musik. Im 30-Sekunden-Test am Worklet starteten bei 44,1 und 48 kHz jeweils alle 63 Schritte, 30 Pendelschläge und eine Klingel. Maximal drei gleichzeitige Effekte, am Ende keiner. Alle 33 WAV-Dateien in `.scratch/adventure-chat/evidence/39/chip03/` sind bytegleich mit den letzten Proben in `steps-audio/`. Für die Hörprobe die Spielkopie neu laden.

## Nachtrag zu Schritten und Pendeluhr

- [x] Leise, variierte Schritte der eigenen Figur auf Holz, Stein, Erde und Gras. Der Fußpunkt bestimmt den Klang auch innerhalb eines Raums. Gras am Waldweg beim Wegweiser begehbar machen.
- [x] Nur die vorhandene Uhr in der Lounge tickt leise in der Nähe. Beide Geräusche folgen den Effekteinstellungen. Keine nachgeholten Geräusche oder Schritte durch fremde Bewegung.
- [x] Zuordnung beim Soundtrack, unverändertes Weltformat. Öffentliche Inhalts-, Mixer- und Browsertests sowie eine Hörprobe für die manuelle Abnahme.

### Ursprüngliche Umsetzung und Prüfung mit 0.2.0

Sol hat für jedes Material zwei kurze Varianten sowie Tick und Tock erstellt. Terra hat den Zugang zur Wiese ergänzt. Nach Sichtprüfung wurde der Zugang neben das violette Blumenbeet verschoben. Positiv- und Negativfälle prüfen den Weg, Blumen, Fels und Wegweiser. Die zusätzliche begehbare Fläche ist eine additive Erweiterung des Referenzinhalts auf 6.1.0. Der Vertrag 1.16.0 bleibt unverändert. Es gibt keine neuen Felder, keine geänderte Interpretation, keine neuen Abhängigkeiten und keine Änderungen an alten Schemas oder Referenzfixtures. Kopien von 6.0.1 behalten den bisherigen Ton.

Die ersten Rendertests scheiterten bei fehlenden Quellen, anschließend bei einem zu hohen Holzpegel. Nach Anpassung bestanden alle 28 damaligen Node-Fälle. CLI, Bundle und WAV-Renderings aller 23 Effekte und der Partitur erfolgreich. Schritte erreichen nach der Nacharbeit Spitzen von 0,036 bis 0,090, das Pendel 0,017 bis 0,020. Die isolierte Probe liegt in `.scratch/adventure-chat/evidence/39/steps-audio/footsteps.wav`. Absolutes Lautheitsempfinden und Langzeiteindruck bleiben menschliche Hörabnahme.

Die erste Browserprüfung zeigte, dass die neue Inhaltsversion die bisherige Audioauswahl verfehlte. Nach der Zuordnung fehlten zunächst die vier neuen Verhaltensweisen. Beim ersten Echtzeitversuch fielen Schritte aus. Sol identifizierte im Technikreview die zweisekündige Belegungsdauer pro Effekt. Die neuen Klänge werden nun einmal von ChipCadence als PCM berechnet und im gemeinsamen Audiokontext abgespielt. Das [Handoff](../../../docs/chipcadence-handoff.md) enthält die lokal reproduzierte Grenze und eine vorgeschlagene Erweiterung. Terra meldete den fehlenden Canvas-Klick und die beim Gehen pausierende Uhr. Beides korrigiert und von beiden nachgeprüft, keine offenen Reviewbefunde. Die abschließende Prüfung deckt auch das Vorbeigehen ab.

Ein zusätzlicher Fehlerfall zeigte, dass eine fehlgeschlagene Web-Audio-Quelle die Spielschleife unterbrechen konnte. Die Wiedergabe verwirft nun nur den betroffenen Klang. Typcheck, Clientbuild und alle 21 gezielten Chromium-Audiofälle einschließlich dieses Fehlerfalls bestanden (`TestResults/steps39/audio-verified.trx`). In der separaten Spielkopie stimmen 132 Clientdateien bytegenau mit dem Build überein. Chromium hat beim Gang aus der Lounge durch den Garten zur Wiese ein Signal für Schritte, Pendel und Musik sowie genau einen Audiokontext bestätigt. Keine externen Anfragen oder Seitenfehler beobachtet. Screenshots unter `.scratch/adventure-chat/evidence/39/steps-lounge.png` und `steps-grass.png`.

### Abschluss und Hörfeedback

Der vollständige Release-Lauf bestand mit 273 Server- und 188 Browserfällen. Er startete vor der letzten Absicherung gegen defekte Quellen und der Klangkorrektur. Der separate Lauf mit 21 Audiofällen erfasst zusätzlich den Ausfall der Quelle. Über beide Läufe bestanden 462 verschiedene Fälle. Belege in `TestResults/steps39`. Drei von der Suite überschriebene Belegbilder aus Ticket 21 wurden wiederhergestellt. Eine getrennte Simulation der Katalogantwort für 6.0.1 bestätigte genau 14 abgerufene Audiodateien einschließlich Partitur.

Nach Rückmeldung zu „klappernden Blechbüchsen“ auf dem Waldweg wurde der Dreieckoszillator mit Tonhöhenverlauf in beiden Steintritten durch gedämpftes Rauschen mit weichem Anstieg und einer leiseren zweiten Berührung ersetzt. Das gilt auch für das Pflaster im Garten, den Talblick und die Treppe. Der Pegel sank um rund 6 dB. Der neue Rendertest scheiterte zunächst an 14,5 Prozent Energie bei 480 Hz. Jetzt bestehen alle 29 Node-Fälle, der Clientbuild und beide erneut geprüften Materialwechsel in Chromium (`stone-final.trx`). Sol hat die Klangänderung ohne technischen Befund geprüft. Beide neu gebündelten Dateien wurden in der laufenden Spielkopie per HTTP bytegenau bestätigt. Bereits geladene Seiten neu laden. Vergleich unter `.scratch/adventure-chat/evidence/39/stone-final.wav`. Ob Stein, Gras und Erde bei Musik angenehm und gut unterscheidbar bleiben, ist offen für die Hörabnahme.

### Hörfeedback zur Werkstatt

Die beiden Holzschritte verwendeten denselben hohlen Schlag wie einige Objektgeräusche. Ein neues, weicher einsetzendes Rauschinstrument ersetzt die Tonoszillatoren nur für die Schritte auf den Holzböden der Werkstatt, Lounge und des Hafens. Keine Änderung an Objekten, Welt, Autorenformat oder Abhängigkeiten. Der neue Test scheiterte zunächst an 25,2 Prozent Energie bei 180 Hz. Der RMS-Pegel über die ersten 150 ms sank bei den beiden Varianten um rund 9 bis 10 dB. Die neuen Spitzen liegen bei 0,041 und 0,040.

Typcheck, Clientbuild, 30 Node-Audiotests, CLI und WAV-Proben sowie alle sechs Fälle in `AudioEnvironmentTests` bestanden (`TestResults/steps39/wood-final.trx`). Auf Terras Vorschlag prüft ein Canvas-Klick in einer isolierten Werkstatt mit zwei Browsern die hörerseitige Zuordnung, wechselnde Varianten, Schrittabstände und Stummschaltung. Sol prüfte Instrument und Regressionstest ohne technischen Befund. Keine erneute Vollsuite für diese Klangänderung. Beide aktualisierten Dateien auf Port 53820 bytegleich per HTTP geprüft. Hörprobe in `.scratch/adventure-chat/evidence/39/wood-final.wav`. Nutzerfeedback „naja etwas besser. kann ich mit leben“. Die gehörte Fassung bleibt bestehen.

## Acceptance criteria
- [x] Geprüftes MIT-Release 0.3.0 über feste GitHub-URL mit Lockfile, Restore ohne Skripte und Clientbuild für ES-Module, Import Map, Worklet, Lizenz und Musik. Nach Nutzerkorrektur vom 20.12. kein Archiv im Repository.
- [x] Eigene Instrumente und Varianten im YAML-Format 1.1.0, gemeinsamer Puls und Leitmotiv, Layer, Marker, Überleitungen, taktgenaue Szenenwechsel, Einschübe und Schleifen.
- [x] Ein Audioplayer pro Client mit Wiedergabe nach Benutzerinteraktion. Letzter bestätigter Raum gewinnt. Keine Wiederholung durch Snapshot, Wiederverbindung oder fremden Raumwechsel. Nur bestätigte Geräusche und musikalische Ereignisse.
- [x] Tastaturbedienbare Spielleiste mit zwei Schaltern und Pegeln, lokaler Speicherung und Ressourcenfreigabe. Fehler und Welten ohne Audio lassen das Spiel benutzbar.
- [x] CLI, WAV-Proben, Builds, Tests, zwei Reviews, Autorenanleitung, lokaler Commit und Spielkopie mit Höranleitung.

## Testgrenzen
Die freigegebenen CLI- und Inhaltsprüfungen decken Validierung, Inspektion, Bundle und Rendern ab. Browser, öffentliche ChipCadence-API und echte Spielkommandos prüfen Spielereignisse, Raumfolge, AudioWorklet, Fehler und Einstellungen. Keine privaten Testzugriffe. Klang, Balance und Langzeiteindruck bleiben Hörabnahme.

## Ursprüngliche Umsetzung und Belege vor dem Nachtrag

- [Anleitung und Versionsprüfung](../../../docs/audio.md) mit Abhängigkeitsbaum, Lizenz, Build, Varianten, Effekten, Update und Hörproben. SHA-256 des Downloads mit der Vorgabe und SHA-512 derselben Bytes mit dem Lockfile verglichen. Nach Nutzerkorrektur das temporäre Archiv entfernt. Die feste GitHub-URL steht in Manifest und Lockfile. npm 12.2.3 wies den ersten Versuch mit EALLOWREMOTE ab. Nur die projektlokale `.npmrc` erlaubt direkte URL-Abhängigkeiten. `npm ci --ignore-scripts` mit leerem Cache und mit Standardcache erfolgreich, jeweils keine gemeldeten Schwachstellen. Globale Einstellung weiter `none`.
- Welt-ID und exakte Inhaltsversion aus dem HTTP-Katalog wählen den Client-Soundtrack. Keine Änderung an Weltdateien, veröffentlichter Semantik, Schemas, Fixtures oder SignalR. Weltformat 1.16.0 und Inhalt 6.0.1 bleiben erhalten. Auch die ältere Referenzwelt mit derselben ID startet ohne Audiozugriffe.
- „Lanterns from the Tide“ mit sieben Szenen, 24 Taktmarkern, sieben Überleitungen, drei eintaktigen Einschüben, 13 Effekten und 15 Instrumenten. Die öffentliche CLI validiert, inspiziert, bündelt und rendert Partitur und Effekte. 18 Node-Tests bestanden. Die sieben Szenen rendern in Stereo bei 48 kHz mit Spitzen zwischen 0,311 und 0,442. Die 84-sekündige Runde durch alle Räume erreicht 0,504. Bei den geprüften Renderings kein Übersteuern und kein Stimmenverlust. Belege in `.scratch/adventure-chat/evidence/39/audio`.
- Rot-Grün-Beispiele waren die fehlende Inhaltsversion im Weltkatalog, nicht auflösbare ES-Module, fehlende Musikdateien und Geräusche, fehlende Klingel beim eigenen Erfolg und der Fokus nach Escape. Die erste Fassung der Bedienelemente entstand vor ihrem isolierten Test. Danach wurde der Test auf Bedienung im echten Spiel umgestellt.
- Sol komponierte die Partitur und die erste Effektpalette. Terra lieferte die erste Bedienung. Im getrennten Spezifikationsreview fand Terra den fehlenden Sitzton nach einer Annäherung. Sol meldete im Standardsreview außerdem die Verwechslung mit dem Schieben, die Belastung durch schnelle UI-Klicks und die Escape-Weitergabe. Die bestätigte eigene Sitzpose löst nun einmal einen eigenen Effekt aus. Escape bleibt im offenen Menü, schnelle Bestätigungstöne werden begrenzt. Die Nachprüfung fand zusätzlich die Reihenfolge von Diagnose und Fehlerstatus beim laufenden Worklet. Die Freigabe reagiert auf den Fehlerstatus.

### Nachprüfung

Typcheck, Clientbuild und Release-Serverbuild nach der Umstellung auf GitHub bestanden. Die 15 gezielten Browserfälle nach den ersten Reviewkorrekturen bestanden. Im anschließenden Lauf mit Figurenaktionen bestanden zunächst 19 von 20 Fällen. Ein mit `dispatchEvent` künstlich versendetes Ereignis erreichte den Fehlerhandler nicht. Der Test ruft jetzt den öffentlichen Web-Audio-Handler `onprocessorerror` mit einem ErrorEvent auf. Er prüft die deaktivierten Regler, das Schließen des Audiokontexts und den noch verfügbaren Chat. Einzeln und im letzten Release-Lauf bestanden alle 20 Fälle (16 Audio- und vier Figurenprüfungen, `TestResults/audio39/verified.trx`). Sol hat die Fehlerbehandlung anschließend erneut geprüft. Beide Reviewachsen ohne offene Befunde. Die Simulation deckt keinen physischen Geräteausfall ab.

Der vollständige Release-Lauf bestand mit 273 Server- und 180 Chromium-Fällen (`TestResults/audio39/audio39_*.trx`). Er startete vor Abschluss der Reviewkorrekturen. Der separate Release-Nachtest enthält vier weitere Fälle. Über beide Läufe sind 457 verschiedene Fälle grün. Die Änderungen an drei von der Suite erzeugten älteren Belegbildern wurden zurückgenommen. Diffprüfung ohne Befund. Keine Änderungen unter `schemas`, `worlds` oder `tests/Fixtures`.

## Manuelle Abnahme

[Die lokale Spielkopie mit 0.3.1 öffnen](http://127.0.0.1:53821/). Die Kopie liegt unter `.scratch/adventure-chat/evidence/39/chip031-game`, beim Start PID 88416. Nur auf Loopback, Spielmodus mit eigener Referenzwelt. Die ältere Kopie auf Port 53820 wurde nicht geändert.

### Schritte und Uhr

1. In der Lounge unter **Ton** nur **Soundeffekte** aktivieren. Auf den Holzdielen hinter dem Tisch direkt unter die Pendeluhr zwischen Bar und Sofa gehen. Dort auf das leise Tick-Tack achten. Zur Gartentür gehen und auf das Verstummen der Uhr achten.
2. Durch den Garten rechts zum Waldweg gehen. Vor dem rechten Wegweiser vom Pflaster durch die Lücke zwischen violetten Blumen und Fels ins Gras gehen und zurück. Die Prüfpunkte in Raumkoordinaten sind (1068, 175) und (1068, 80). Auch ohne Raumwechsel soll der nächste Auftritt weicher klingen.
3. Rechts zum Hügelpfad gehen und vom unteren Erdweg die Steinstufen hinaufgehen. Mit Musik wiederholen. Im zweiten Fenster nur die andere Figur laufen lassen. Eigene Schritte sollen beim Stehen verstummen. **Soundeffekte** ausschalten und prüfen, dass die Musik weiterläuft.

### Bisherige Musik und Aktionen

1. In die Referenzwelt eintreten. Unter **Ton** mit geringer Musiklautstärke beginnen. Effekte separat aktivieren und die Lounge-Klingel drücken. Zum Vergleich Musik ausschalten, dann wieder einblenden. Bei Neuladen bleiben beide Pegel gespeichert. Erst nach erneutem Aktivieren darf Ton beginnen.
2. An der geschlossenen Kapitänstruhe **Ziehen → Drücken → Ziehen → Öffnen** wählen. Nach dem Riegel soll ein kurzer musikalischer Fund folgen. Im zweiten Fenster bleibt die Änderung sichtbar, die Fanfare lokal.
3. Rechts in den Garten gehen. Am Futterkasten **Ziehen → Öffnen → Öffnen** wählen. Auf Papier und Einwurf beim Brief achten. Am Gartenbogen die Werkstatttür schließen und öffnen. In der Werkstatt den Stuhl ziehen und benutzen. Am Schalter das Hafengitter bewegen.
4. Über den Waldweg, Hügelpfad und Talblick zum Kai gehen. Auf gemeinsame Melodie, Änderungen der Instrumente und eintaktige Überleitungen achten. Auch direkt wieder zurücklaufen. Das letzte bestätigte Raumziel muss gewinnen. Einen Raum mindestens 45 Sekunden lang hören.
5. Am Nebelhorn **Öffnen → Ziehen → Drücken → Ziehen → Ziehen → Drücken**. Erst kurz, dann lang. Die Regatta beginnt mit dem Licht am Turm und einem musikalischen Einschub. Über das Gitter in die Werkstatt zurückkehren.
6. Im Gespräch mit Nela **Ton** per Tastatur öffnen und mit Escape schließen. Das Gespräch bleibt bestehen. Raumchat und Weltwechsel prüfen.

**Hörgrenze** Technisch geprüft wurden Audiosignal, Pegel, Zeitraster, Schleifen, Mixer und Ereignisse. Keine eigene akustische Beurteilung über Lautsprecher oder Kopfhörer. Für die spätere Sammelabnahme siehe Status.
