# Musik und Geräusche in Adventure Chat

In der Referenzwelt **Ton** öffnen. Musik und Soundeffekte getrennt einschalten. Die Pfeiltasten ändern den fokussierten Pegel. Escape schließt das Menü. Die Schalter und Pegel bleiben pro Browser und Ursprung unter `adventure-chat-audio` gespeichert. Nach einem Neuladen startet die Wiedergabe erst mit **Ton aktivieren** oder einer neuen Bedienung im Mixer. Ohne lokalen Speicher funktioniert die aktuelle Sitzung weiter.

## „Lanterns from the Tide“

Das Stück spielt im Dreivierteltakt bei 105 Schlägen pro Minute. Das Leitmotiv steigt von D über F und A bis H und fällt auf A zurück. Sechs viertaktige Phrasen ergeben rund 41 Sekunden. Jede Szene hat einen eigenen Einstieg, eine weitere Phrasenvariation und eine eigene Mischung. Die Musikerstimmen teilen sich die Uhr. Der ausgeschaltete Musikkanal läuft nach Aktivierung lautlos mit, damit der Wiedereinstieg die Position behält.

| Raum und Szenen-ID | Akzent |
| --- | --- |
| Lounge · `lounge` | Rohrblattmelodie über Bass und gezupften Saiten |
| Garten · `garden` | Flötenantworten und leichtere Begleitung |
| Werkstatt · `workshop` | Gezupfter Puls, Bürsten und betonte Mechanik |
| Hafen · `harbour` | Kräftiger Bass, Flöte und heller Gegenrhythmus |
| Waldweg · `tour-map` | Ruhige Flächen ohne Schlagwerk |
| Hügelpfad · `tour-depth` | Aufsteigende Flötenfigur |
| Talblick · `tour-combined` | Lange Harmonien und zurückgenommener Bass |

Am nächsten Taktmarker beginnt eine eintaktige Überleitung. Vor dem Ausstieg ersetzt ein neues Ziel das vorherige. Eine schon begonnene Überleitung läuft zu Ende. Die letzte angeforderte Szene bestimmt dann den weiteren Verlauf. Die Musik setzt an einem benannten Zielmarker ein. Die drei eintaktigen Einschübe beim Lesen des Briefes, Öffnen der Truhe und Start der Regatta laufen ab dem nächsten Schlag. Danach setzt der Player an der unterbrochenen Stelle fort.

## Zuständigkeiten und Grenzen

- [Zuordnung](../src/AdventureChat.Client/src/audio/reference-audio.ts) verbindet `reference` mit Inhaltsversion `6.0.1`, den Raum-IDs, Objekt-IDs und bestätigten Zielzuständen. Beim nächsten Inhaltsrelease diese Zuordnung und die Tests prüfen. Kopien mit gleicher Identität erhalten denselben Ton. Andere Versionen, fremde Welt-IDs, Legacy-Betrieb und Editor laden keine Musik.
- [Wiedergabe](../src/AdventureChat.Client/src/audio/game-audio.ts) lädt die lokalen Bundles vor und ruft `play()` aus der Bedienung auf. Erst dann startet das Worklet. Ein fehlender Effekt bleibt stumm. Fällt das Stück, die Bibliothek oder das Worklet aus, bleibt das Spiel benutzbar. Weltwechsel, Spielstopp und Verlassen der Seite geben den Player frei.
- Nur endgültig bestätigte eigene Objektaktionen erhalten `playSfx` und gegebenenfalls `playCue`. Der Stuhl knarrt beim ersten bestätigten Einnehmen der Sitzpose. Eine laufende Annäherung oder Geste reicht dafür nicht aus. Weder verknüpfte Nebenwirkungen noch fremde Aktionen lösen einen zweiten Ton aus. Die Größenumschaltung gibt eine leise lokale Bestätigung, sofern kein Effekt aktiv ist. Sind alle vier Effektplätze belegt, entfällt ein weiteres Geräusch. Die Musik läuft weiter.
- Die Zuordnung gehört zum Client. Es werden keine Pfade aus Weltpaketen für Musik geöffnet. Das Adventure-Chat-Format 1.16.0 und der Inhalt 6.0.1 bleiben unverändert. Kein neues Autorenfeld, keine geänderte Interpretation, daher kein SemVer-Schritt für die Welt. Die API ergänzt nur die vorhandene Inhaltsversion im Weltkatalog.

## Komponieren und prüfen

Im Verzeichnis `src/AdventureChat.Client` mit Node 22, 24 oder 26 arbeiten. Nach `npm ci --ignore-scripts` stehen die vollständigen Regeln in `node_modules/chipcadence/docs/FORMAT.md` und die öffentliche API in `docs/API.md` desselben Pakets.

1. Für ein neues Stück einen eigenen Unterordner in `audio/` mit `rooms.yaml` und `instruments/` anlegen. Die [Partitur](../src/AdventureChat.Client/audio/reference/rooms.yaml) zeigt die Struktur. Dokumente tragen `version: "1.1.0"` und `kind: song` oder `kind: instrument`. Instrumente relativ zur Songdatei referenzieren. Tracks mit Instrument, Pegel, Panorama und Layer versehen. Die Reihenfolge der Patterns in `sequence` und den wiederholten Bereich in `loop` angeben. Der Endindex ist exklusiv.
2. Für eine neue Variante ein Pattern gleicher Zeilenzahl schreiben. In der Partitur bedeutet `"5 F4 2 0.66"` ab Zeile 5 zwei Sechzehntel auf F4 mit Anschlagsstärke 0,66. Bei vier Zeilen pro Schlag ergeben zwölf Zeilen einen Takt. Unter `scenes` die Raum-ID, `variations`, `layers`, `fadeSeconds` und eine eigene `bridge` anlegen. Unter `exits` Taktmarker im Loop mit passenden `target`-Markern verbinden. Die Raum-ID auch in die Szenenliste der Zuordnung und in den Raumtest aufnehmen.
3. Für einen Effekt unter `audio/reference/sfx/` einen kurzen Song ohne Loop und bei Bedarf ein Instrument unter `sfx/instruments/` anlegen. Den Dateistamm in `effects` und beim passenden Objekt und Zielzustand eintragen. Der Build bündelt alle Songs direkt im Ordner. Der Name `rooms` ist für die Partitur reserviert. Den Rendertest erweitern. Ein musikalischer Einschub ist dagegen ein eigenes Pattern der Partitur. Dessen Namen als `cue` beim Zielzustand ergänzen und Rückkehr und Taktlage testen.
4. Bei einem zweiten Soundtrack auch [Buildpfade](../src/AdventureChat.Client/scripts/bundle-audio.mjs), Auswahl in `main.ts` und die Zuordnung für dessen Welt und Inhaltsversion ergänzen. Eigene gleichnamige Räume in fremden Welten dürfen keinen Ton aus der Referenzwelt auslösen.

```powershell
npm run typecheck
npm run build
npm run test:audio
npm run preview:audio
```

Der Build kopiert die JavaScript-Module, Worklet und MIT-Lizenz nach `wwwroot/js/lib/chipcadence`. Die geprüften, eigenständigen YAML-Bundles landen als `.txt` unter `wwwroot/js/audio-assets/reference`. Nur Quellen bearbeiten. Der Browser verwendet die lokale Import Map in `index.html`. localhost oder HTTPS sind für AudioWorklet nötig.

[Die Hörproben](../src/AdventureChat.Client/scripts/audio-preview.mjs) entstehen in `.scratch/adventure-chat/evidence/39/audio`. Der Befehl ruft für die Partitur und jeden Effekt die lokale CLI mit `validate`, `inspect --audio --json`, `bundle` und `render` auf. Zusätzlich rendert der öffentliche Mixer jede Szene als eigene 48-kHz-Stereo-WAV. `rooms.wav` ist die Grundfassung ohne Szenenwahl. Die Raumdateien enthalten einen Durchlauf samt Ausklang. In `tour.wav` führt eine 84-sekündige Runde durch alle sieben Räume. Der Brief erklingt ab Sekunde 17, die beiden Hornsignale ab Sekunde 55. Schleifen und Übergänge zusätzlich im Spiel anhören.

## ChipCadence aktualisieren

Die [MIT-Library](https://github.com/mcnilz/ChipCadence/releases/tag/v0.2.0) liefert den adaptiven Player, das lokale Worklet und dieselbe Validierung für Build und Browser. Vorgerenderte Hintergrunddateien würden für die vielen Übergänge zusätzliche Kombinationen erfordern. Es gibt keinen zweiten Synthesizer im Spiel. Die Bibliothek wird vom Auftraggeber gepflegt. Bei 0.x vor jedem Update die öffentliche API und das Worklet gemeinsam prüfen.

Die [Release-Datei 0.2.0](https://github.com/mcnilz/ChipCadence/releases/download/v0.2.0/chipcadence-0.2.0.tgz) hat SHA-256 `3281819d3fb17859349d002b634029a4aba77283a5551b3b8199793c12a83e0b`. Das Lockfile bindet dieselben Bytes mit SHA-512. Die [lokale npm-Konfiguration](../src/AdventureChat.Client/.npmrc) erlaubt npm 12 mit `allow-remote=root` URL-Abhängigkeiten direkt im Clientmanifest. Das gilt auch für künftig dort eingetragene URLs. Transitive URL-Abhängigkeiten bleiben gesperrt. Ein frischer Restore benötigt Zugang zum Release auf GitHub. Kein Archiv im Repository und keine globale npm-Änderung.

Der hinzugekommene npm-Baum besteht ausschließlich aus `chipcadence@0.2.0`. Das Paket hat keine Laufzeit-, optionalen oder Peer-Abhängigkeiten und keine Installationsskripte. Sein Entwicklungskompiler TypeScript 7.1.2 wird beim Konsumenten nicht darüber installiert. Die Paketbefehle für Build, Test, Release, Prepack und lokalen Server laufen beim Restore nicht. Die MIT-Lizenz wird als `LICENSE.txt` mitgeliefert.

1. Neues Release vorübergehend außerhalb des Repositorys laden. `Get-FileHash -Algorithm SHA256` mit der freigegebenen Summe vergleichen. Archivliste, Lizenz, Manifest, Laufzeitbaum, Skripte und Änderungen an API, Node-Voraussetzungen und Format prüfen.
2. Unter `dependencies.chipcadence` die Release-URL einschließlich Tag und Dateiversion eintragen. Im Client `npm install --package-lock-only --ignore-scripts` ausführen. URL, genaue Version und SHA-512-Integrität mit dem geprüften Download vergleichen.
3. `npm ci --ignore-scripts` und `node node_modules/chipcadence/cli/chipcadence.mjs --version --json` prüfen. Library und Musikformat sind unabhängig. Module, Import Map, CLI-Prüfungen und Browsertests abgleichen. Nach den obigen vier Befehlen den Server bauen, die Lösung testen und die Hörabnahme wiederholen.
4. Den vollständigen Baum mit `npm ls --all` prüfen. `package.json`, `package-lock.json` und die aktualisierten Belege gemeinsam versionieren.
