# Musik und Geräusche in Adventure Chat

In der Referenzwelt **Ton** öffnen. Musik und Soundeffekte getrennt einschalten. Die Pfeiltasten ändern den fokussierten Pegel. Escape schließt das Menü. Die Schalter und Pegel bleiben pro Browser und Ursprung unter `adventure-chat-audio` gespeichert. Nach einem Neuladen startet die Wiedergabe erst mit **Ton aktivieren** oder einer neuen Bedienung im Mixer. Ohne lokalen Speicher funktioniert die aktuelle Sitzung weiter.

## Klang der Gezeiten

Die [Welt chimes](../worlds/chimes/world.yaml) bringt vier lokale PCM-Dateien mit. Das [Erzeugungsskript](../scripts/generate-chimes.mjs) erzeugt sie mit `node scripts/generate-chimes.mjs` ohne Fremdaufnahmen. Zwei Varianten derselben zwölfsekündigen Musik verwenden fünf Schläge pro Takt. In der Werkstatt antwortet eine zweite Stimme auf die hohen Töne vom Kai. Am Kai überlagern sich zwei unterschiedlich schnelle Wellen. Die Glocke setzt sich aus drei abklingenden Teiltönen zusammen.

Für die Hörprobe zunächst nur **Soundeffekte** einschalten. Das Wasser rauscht, die Musik bleibt aus. **Drücke** auf die Glocke bleibt ohne Signal, bis **Schau an** auf den Vollmond angewendet wurde. Dann erneut drücken. **Ziehe** setzt die Glocke zurück. Die zweite Person hört weiterhin nur das Wasser. **Musik** einschalten und durch die Tür links in die Werkstatt gehen. Dort verstummt das Wasser und das musikalische Motiv verändert sich. Beide Pegel unabhängig prüfen.

[Raumklänge im Weltformat](../CONTENT-FORMAT.md#raumklänge-ab-1250) beschreibt Ressourcen und Grenzen. Maximal vier Einzelklänge können sich überlagern. Ein fehlgeschlagener Wiedergabestart blockiert keine Spielhandlung.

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
| Küstentreppe · `coastal-steps` | Absteigende Rohrblattfigur, Flötenantwort und zunehmender Rhythmus am Übergang zum Kai |

Am nächsten Taktmarker beginnt eine eintaktige Überleitung. Vor dem Ausstieg ersetzt ein neues Ziel das vorherige. Eine schon begonnene Überleitung läuft zu Ende. Die letzte angeforderte Szene bestimmt dann den weiteren Verlauf. Die Musik setzt an einem benannten Zielmarker ein. Die drei eintaktigen Einschübe beim Bergen des Schlüssels, Öffnen der Truhe und Start der Regatta laufen ab dem nächsten Schlag. Danach setzt der Player an der unterbrochenen Stelle fort.

## Schritte und Pendeluhr

Für den ersten Vergleich nur **Soundeffekte** aktivieren. Dann die Musik dazunehmen. Die eigene Figur setzt pro vollständigem Laufzyklus einen leisen Akzent. Zwei Varianten wechseln sich ab. Beim Stillstehen verstummen die Schritte. Eine Bewegung der anderen Spieler oder NPCs bleibt lokal stumm.

| Untergrund | Wo er zu hören ist |
| --- | --- |
| Holz | Dielen der Lounge und Werkstatt, Planken am Hafen und am Fuß der Küstentreppe |
| Stein | Garten, Waldweg, Treppe am Hügelpfad, Talblick und Stufen der Küstentreppe |
| Gras | Am Waldweg vom Pflaster bei (1068, 175) durch die Lücke zwischen violetten Blumen und Fels zur Wiese bei (1068, 80) gehen |
| Erde | Unterer Weg am Hügelpfad, links und rechts der Treppe |

Die Lounge-Uhr hängt zwischen Bar und Sofa. Hinter dem Tisch bei (288, 240) ist ihr Tick-Tack zu hören. Zum Vergleich zur Gartentür gehen. Der Hörbereich reicht 72 Raumpixel um den Bodenpunkt unter der Uhr. Alle anderen Räume bleiben ohne periodische Geräuschquelle.

Die [Materialzuordnung](../src/AdventureChat.Client/src/audio/reference-audio.ts) wird beim Schritt anhand des Fußpunkts in Raumkoordinaten ausgewertet. Für einen weiteren Belag die Varianten `step-<material>-a` und `step-<material>-b` als kurze Songs anlegen, die Materialliste in [walking-sounds.ts](../src/AdventureChat.Client/src/audio/walking-sounds.ts) ergänzen und den Bereich bei `surface` festlegen. Dazu einen tatsächlich begehbaren Übergang in der Referenzwelt prüfen. Der Raumeditor ändert diese Zuordnung nicht.

## Zuständigkeiten und Grenzen

- Die Zuordnung gilt für `reference` mit Inhaltsversion `7.1.0`, `7.0.0` und `6.1.0`. Version `6.0.1` behält ihre Musik und bisherigen 13 Effekte ohne Schritte und Uhr. Beim nächsten Inhaltsrelease die Zuordnung und die Tests prüfen. Kopien mit gleicher Identität erhalten denselben Ton. Andere Versionen, fremde Welt-IDs, Legacy-Betrieb und Editor laden diese Referenzmusik nicht. Eigene Raumklänge im Weltpaket haben Vorrang.
- [Wiedergabe](../src/AdventureChat.Client/src/audio/game-audio.ts) lädt die lokalen Bundles vor und ruft `play()` aus der Bedienung auf. Erst dann startet das Worklet. Ein fehlender Effekt bleibt stumm. Fällt das Stück, die Bibliothek oder das Worklet aus, bleibt das Spiel benutzbar. Weltwechsel, Spielstopp und Verlassen der Seite geben den Player frei.
- Bei Objektaktionen lösen erst endgültig bestätigte eigene Handlungen `playSfx` und gegebenenfalls `playCue` aus. Der Stuhl knarrt beim ersten bestätigten Einnehmen der Sitzpose. Eine laufende Annäherung oder Geste reicht dafür nicht aus. Weder verknüpfte Nebenwirkungen noch fremde Aktionen lösen einen zweiten Ton aus. Die Größenumschaltung gibt eine leise lokale Bestätigung, sofern kein Effekt aktiv ist.
- Schritte und Pendel laufen über `player.playSfx(song, { tailSeconds: 0.1 })` im selben Worklet wie die übrigen Geräusche. Die 100 ms gelten ab dem musikalischen Ende. Für Aktionen und Bedientöne bleibt der Standardausklang von zwei Sekunden erhalten. Der Effekteregler steuert alle Geräusche.
- Der Mixer hat vier Plätze. Der Client zählt Schritt und Tick desselben Bildes gemeinsam und hält nach dem zuletzt gemeldeten Stand einen Platz für eine Aktion frei. Die Meldung kommt asynchron. Bei Überlast kann der Mixer einen weiteren Effekt ablehnen. Die Musik läuft weiter. Bei unterbrochenem Audiokontext, im Hintergrund und nach langen Bildpausen werden keine Schritte oder Uhrschläge nachgeholt.
- Die Zuordnung der ChipCadence-Stücke gehört zum Client. Weltpakete mit eigenen WAV-Dateien nutzen die separate Medienwiedergabe. In 7.0.0 sind die Einschübe an das Bergen des Schlüssels, das Öffnen der Truhe und den erfolgreichen Start am Horn gebunden. Die alten Fassungen behalten die Klangzuordnung ihrer früheren Aktionen.

## Komponieren und prüfen

Im Verzeichnis `src/AdventureChat.Client` mit Node 22, 24 oder 26 arbeiten. Nach `npm ci --ignore-scripts` stehen die vollständigen Regeln in `node_modules/chipcadence/docs/FORMAT.md` und die öffentliche API in `docs/API.md` desselben Pakets.

1. Für ein neues Stück einen eigenen Unterordner in `audio/` mit `rooms.yaml` und `instruments/` anlegen. Die [Partitur](../src/AdventureChat.Client/audio/reference/rooms.yaml) zeigt die Struktur. Dokumente tragen `version: "1.1.0"` und `kind: song` oder `kind: instrument`. Instrumente relativ zur Songdatei referenzieren. Tracks mit Instrument, Pegel, Panorama und Layer versehen. Die Reihenfolge der Patterns in `sequence` und den wiederholten Bereich in `loop` angeben. Der Endindex ist exklusiv.
2. Für eine neue Variante ein Pattern gleicher Zeilenzahl schreiben. In der Partitur bedeutet `"5 F4 2 0.66"` ab Zeile 5 zwei Sechzehntel auf F4 mit Anschlagsstärke 0,66. Bei vier Zeilen pro Schlag ergeben zwölf Zeilen einen Takt. Unter `scenes` die Raum-ID, `variations`, `layers`, `fadeSeconds` und eine eigene `bridge` anlegen. Unter `exits` Taktmarker im Loop mit passenden `target`-Markern verbinden. Die Raum-ID auch in die Szenenliste der Zuordnung und in den Raumtest aufnehmen.
3. Für einen Effekt unter `audio/reference/sfx/` einen kurzen Song ohne Loop und bei Bedarf ein Instrument unter `sfx/instruments/` anlegen. Den Dateistamm in `effects` und beim passenden Objekt und Zielzustand eintragen. Der Build bündelt alle Songs direkt im Ordner. Der Name `rooms` ist für die Partitur reserviert. Den Rendertest erweitern. Ein musikalischer Einschub ist dagegen ein eigenes Pattern der Partitur. Dessen Namen als `cue` beim Zielzustand ergänzen und Rückkehr und Taktlage testen.
4. Bei einem weiteren fest eingebauten ChipCadence-Soundtrack auch [Buildpfade](../src/AdventureChat.Client/scripts/bundle-audio.mjs), Auswahl in `main.ts` und die Zuordnung für dessen Welt und Inhaltsversion ergänzen. Eigene gleichnamige Räume in fremden Welten dürfen keinen Ton aus der Referenzwelt auslösen.

```powershell
npm run typecheck
npm run build
npm run test:audio
npm run preview:audio
```

Der Build kopiert die JavaScript-Module, Worklet und MIT-Lizenz nach `wwwroot/js/lib/chipcadence`. Die geprüften, eigenständigen YAML-Bundles landen als `.txt` unter `wwwroot/js/audio-assets/reference`. Nur Quellen bearbeiten. Der Browser verwendet die lokale Import Map in `index.html`. localhost oder HTTPS sind für AudioWorklet nötig.

[Die Hörproben](../src/AdventureChat.Client/scripts/audio-preview.mjs) entstehen in `.scratch/adventure-chat/evidence/39/audio`. Der Befehl ruft für die Partitur und jeden Effekt die lokale CLI mit `validate`, `inspect --audio --json`, `bundle` und `render` auf. Zusätzlich rendert der öffentliche Mixer jede Szene als eigene 48-kHz-Stereo-WAV. `rooms.wav` ist die Grundfassung ohne Szenenwahl. Die Raumdateien enthalten einen Durchlauf samt Ausklang. In `tour.wav` führt eine 84-sekündige Runde durch alle acht Räume. Der Fund erklingt ab Sekunde 49, das Startsignal ab Sekunde 57. Schleifen und Übergänge zusätzlich im Spiel anhören.

`footsteps.wav` bietet zwölf Sekunden ohne Musik. Zuerst kommen je vier Schritte auf Holz, Stein, Gras und Erde. Ab Sekunde 8,25 folgen vier Pendelschläge. Für diese Probe gilt der volle Effektepegel.

## ChipCadence aktualisieren

Das [Handoff für kurze Effekte](chipcadence-handoff.md) ist mit Version 0.3.0 umgesetzt. Die Hörprobe `footsteps.wav` verwendet dieselbe Option für kurze Effekte wie das Spiel.

Die [MIT-Library](https://github.com/mcnilz/ChipCadence/releases/tag/v0.3.1) liefert den adaptiven Player, das lokale Worklet und dieselbe Validierung für Build und Browser. Vorgerenderte Hintergrunddateien würden für die vielen Übergänge zusätzliche Kombinationen erfordern. Es gibt keinen zweiten Synthesizer im Spiel. Die Bibliothek wird vom Auftraggeber gepflegt. Bei 0.x vor jedem Update die öffentliche API und das Worklet gemeinsam prüfen.

Die [Release-Datei 0.3.1](https://github.com/mcnilz/ChipCadence/releases/download/v0.3.1/chipcadence-0.3.1.tgz) hat SHA-256 `b5fbcc8f7087973bbc1b23208a07adc4a649423a7455248b76ffa5793042d923`. Das Lockfile bindet dieselben Bytes mit SHA-512. Die [lokale npm-Konfiguration](../src/AdventureChat.Client/.npmrc) erlaubt npm 12 mit `allow-remote=root` URL-Abhängigkeiten direkt im Clientmanifest. Das gilt auch für künftig dort eingetragene URLs. Transitive URL-Abhängigkeiten bleiben gesperrt. Ein frischer Restore benötigt Zugang zum Release auf GitHub. Kein Archiv im Repository und keine globale npm-Änderung.

Der npm-Baum für Audio besteht ausschließlich aus `chipcadence@0.3.1`. Das Paket hat keine Laufzeit-, optionalen oder Peer-Abhängigkeiten und keine Installationsskripte. Sein Entwicklungskompiler TypeScript 7.1.2 wird beim Konsumenten nicht darüber installiert. Die Paketbefehle für Build, Test, Release, Prepack und lokalen Server laufen beim Restore nicht. Die MIT-Lizenz wird als `LICENSE.txt` mitgeliefert.

1. Neues Release vorübergehend außerhalb des Repositorys laden. `Get-FileHash -Algorithm SHA256` mit der freigegebenen Summe vergleichen. Archivliste, Lizenz, Manifest, Laufzeitbaum, Skripte und Änderungen an API, Node-Voraussetzungen und Format prüfen.
2. Unter `dependencies.chipcadence` die Release-URL einschließlich Tag und Dateiversion eintragen. Im Client `npm install --package-lock-only --ignore-scripts` ausführen. URL, genaue Version und SHA-512-Integrität mit dem geprüften Download vergleichen.
3. `npm ci --ignore-scripts` und `node node_modules/chipcadence/cli/chipcadence.mjs --version --json` prüfen. Library und Musikformat sind unabhängig. Module, Import Map, CLI-Prüfungen und Browsertests abgleichen. Nach den obigen vier Befehlen den Server bauen, die Lösung testen und die Hörabnahme wiederholen.
4. Den vollständigen Baum mit `npm ls --all` prüfen. `package.json`, `package-lock.json` und die aktualisierten Belege gemeinsam versionieren.
