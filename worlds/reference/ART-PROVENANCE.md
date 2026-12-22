# Bildherkunft und Bearbeitungen

Die Raumhintergründe, Mara/Bruno und Legacy-Sheets wurden mit dem vorhandenen Design Guide vom Benutzer geliefert. Der Guide bezeichnet die Motive als generiert. Genaues Erzeugungsmodell, ursprüngliche Prompts, Urheber und weitergehende Nutzungsrechtsbelege liegen hier nicht vor. Dieses Projekt vergibt dafür keine erfundene Lizenz. Vor einer Weiterveröffentlichung sind die Rechte separat zu klären.

Ticket 16 erhält sämtliche gelieferten Originale bytegetreu. Die Spielbilder unter `assets/images/` entstehen lokal mit `scripts/build-reference-art.ps1`:

- `*-runtime.png`: proportionale Abtastung der 1280 × 720-Vorlagen auf 640 × 360, ohne Glättung. Der bestehende Autorenvertrag verlangt zur Raumgröße passende PNG-Abmessungen.
- `*-table.png`: nachgezogene Silhouetten und transparente Zwischenräume, mit unveränderten RGB-Pixeln aus den Originalräumen. Die Masken werden mit derselben Abtastung wie der Hintergrund verarbeitet. Ein ImageGen-Freistellungsversuch vom 05.11.2026 wich geometrisch ab und wurde nicht ins Weltpaket übernommen.
- `mara.png`, `bruno.png`: bytegleiche Kopien der neuen Lieferung unter `design-guide/assets/characters/native128/`. Sheets 512 × 384 mit 128 × 128-Frames und 125 sichtbaren Körperpixeln, Fußanker unten mittig. Bei Raumhöhe 128 zeichnet der Renderer ohne Größenänderung. Ältere 64 × 96-Figurenoriginale bleiben erhalten. Die vorherige Vergrößerung der 64 × 72-Spielraster entfällt.

Die Charakterisierung und Gestaltungsleitlinien im Design Guide bleiben erhalten. Seine Integrationsabschnitte wurden auf tatsächliche Dateipfade und Prüfungen aktualisiert. Eine technische Prüfung ersetzt keine gestalterische oder rechtliche Freigabe.

Formatversion 1.4.0 ist wegen Figurenkatalog und Raumobjekten erforderlich und bereits ausdrücklich unterstützt. Inhaltsversion 2.0.0 statt 1.0.1: Art Direction und navigierbare Raumgeometrie wurden grundlegend ersetzt; veröffentlichte Platzierungen sind nicht mehr unverändert zugesichert. Nach Benutzerfeedback zur Relation Figur/Möbel korrigiert 2.0.1 die Figurengröße; reine visuelle Patchkorrektur ohne geänderte Navigation. Keine neuen Schemafelder und keine Änderung der Interpretation des Autorenformats. Alte Schemas und `tests/Fixtures/reference-v1` aus b3d0b83 bleiben unverändert.

Inhaltsversion 2.0.2 ersetzt die hochskalierten Spielgrafiken durch die native128-Lieferung aus Open Design; visuelle Patchkorrektur bei unveränderter Navigation, IDs und Formatinterpretation. Laut Lieferbeleg wurden die Figuren generativ neu gezeichnet und anschließend in ein gemeinsames Raster mit binärem Alpha und reduzierter Palette gebracht. Herkunft, Quellen und Prüfgrenzen sind im unverändert erhaltenen [Lieferbeleg](design-guide/assets/characters/native128/HERKUNFT-UND-PRUEFUNG.md) dokumentiert; daraus folgt keine neue Lizenzbehauptung.

Das gelieferte Python/Pillow-Werkzeug bleibt bewusst lokal und unversioniert als Archiv der Grafikbearbeitung; es wird durch den Anwendungsbuild weder aufgerufen noch benötigt. Es wurde für die Integration nicht ausgeführt und nicht als Projektwerkzeug aufgenommen. Der unveränderte Lieferbeleg beschreibt die ursprüngliche lokale Lieferung einschließlich dieses Werkzeugs. Ein sauberer Checkout reproduziert die Spielgrafiken mit dem bestehenden PowerShell-Bildbuild aus den versionierten fertigen PNG-Sheets, ohne Python/Pillow; keine neuen Projektabhängigkeiten. Profil-Gegenphasen sind laut Lieferung subtil; Bewegungsgefühl und menschliche Sichtabnahme bleiben offen.

## Demo-Ergänzungen Ticket 13 · 09.11.2026
Die damaligen drei demo-*.png-Hintergründe und mara-top-down.png/bruno-top-down.png waren originale schematische Pixelzeichnungen aus scripts/generate-depth-art.js, ohne externe Quellen. Ticket 19 ersetzt ausschließlich diese fünf Referenzgrafiken. Andere Welten und die gelieferten Adventure-Originale bleiben unverändert.

## Lokale Lieferung Ticket 19 · 09.11.2026

Die Gestaltung entstand über das installierte Plugin mit **Local Codex**, angefordertem Modell GPT-6.1 Sol und vorhandener ChatGPT-Anmeldung. Kein OpenDesign-Cloud-Erzeugungslauf und kein BYOK. Der Ablauf nutzte das eingebaute Bildwerkzeug; das ist keine Zusicherung eines vollständig offline laufenden Bildmodells. Exaktes Bildmodell, Urheber und zusätzliche Lizenzbelege wurden nicht geliefert und werden nicht erfunden. Der Benutzer bestätigte die Entwurfsrichtung mit „passt“; die endgültige Spielabnahme bleibt separat.

Portable Lieferung: [tour-v3](design-guide/assets/tour-v3/README.md). Die drei freigegebenen Hintergrund-Zielfassungen wurden bytegleich übernommen. Ihre breiteren Generierungsoriginale bleiben gesondert erhalten; proportionaler Beschnitt auf 1280×360 bzw. 640×360, keine Stauchung. Beide Draufsichtfiguren wurden anhand der kanonischen Entwürfe neu in Richtungen/Posen erzeugt und durch gezielte Posekorrekturen ergänzt. Die Rastermontage beschneidet und reinigt Alpha, skaliert proportional ohne Glättung und montiert Zellen. Sie erfindet keine fehlenden Posen.

Die finalen Sheets sind 512×384, vier Spalten/drei Reihen rechts/hinten/vorne, links im bestehenden Renderer gespiegelt. Jede Zelle enthält 120 sichtbare Körperpixel (y8–127), binäres Alpha und Fußanker (64,128). Bei 32px-Rahmen bleiben 30 sichtbare Pixel. Generierungsquellen, Prompts, Montagezuordnung, technische Messungen und Kontaktbögen sind getrennt archiviert. Technische Messungen nehmen weder Anatomie noch Bewegungsgefühl oder Rechte ab.

`scripts/build-reference-art.ps1` kopiert die fünf fertigen Tourbilder bytegleich ins Spiel und rekonstruiert weiter die unveränderten früheren Referenzbilder. Kein Generator oder zusätzliche Bibliothek ist beim Anwendungsbuild erforderlich. `generate-depth-art.js` schreibt ausschließlich nach map/scroll. Keine neue direkte Abhängigkeit.

Inhalt **3.0.0** statt 2.1.0: Neue Laufpolygone/Hindernisse und an die sichtbaren Wege verschobene Spawns/Ausgänge machen frühere Platzierungen teilweise ungültig. Stabile IDs und Verbindungen, Perspektiven, Raum-/Ausschnittgrößen, Höhen, Tiefenfaktoren und Geschwindigkeiten bleiben erhalten. Format **1.5.0**, dessen Interpretation und alle veröffentlichten Schemas bleiben unverändert. Unveränderte ältere Fixtures prüfen die Abwärtskompatibilität; dies ist eine neue Inhaltsausgabe, kein neues Autorenformat.

## Werkstatt · Ticket 23

Sieben Werkstattgrafiken sind bytegleiche Spielkopien der projektinternen Pixelzeichnungen aus der abgenommenen Testwelt von Ticket 22 (Commit `c8be2e8`). Für Ticket 23 wurden die Motive als Raumobjekte neu platziert und teilweise im vorhandenen Renderer skaliert. Der Tisch verwendet die vorhandene Spielgrafik `garden-table.png`. Die PNG-Originale liegen weiterhin in den beiden [Testwelten von Ticket 22](../../tests/Fixtures/interaction-review/) und die bisherigen Referenzbilder behalten ihre Herkunft.

| Spielgrafik | Original unter `tests/Fixtures/interaction-review` |
| --- | --- |
| `workshop.png` | `interactions/assets/images/background.png` |
| `workshop-door-closed.png` | `navigation/assets/images/door-closed.png` |
| `workshop-chair.png` | `navigation/assets/images/wooden-chair.png` |
| `workshop-switch-off.png`, `workshop-switch-on.png` | `interactions/assets/images/switch-off.png`, `switch-on.png` |
| `workshop-gate-closed.png`, `workshop-gate-open.png` | `interactions/assets/images/gate-closed.png`, `gate-open.png` |

Die Kopien übernehmen den vorhandenen Rechte- und Lizenzstand der Projektgrafiken. Für diese Motive kamen keine Drittquellen oder zusätzlichen Lizenzen hinzu. Die fertigen Spielkopien gehören zum Weltpaket und liegen als PNG im Repository.

`workshop-garden-entrance.png` ist eine Überarbeitung desselben Holztürmotivs für den Garten. Der Auftrag an die integrierte Bildbearbeitung war eine geschlossene, erwachsenengroße Eichentür mit Brettern und Eisenbeschlägen. Die abgenommene niedrige Gartenmauer gab grauen Stein, Efeu und warmes Licht am linken Rand vor. Die Werkstatttür aus Ticket 22 war die Motivvorlage und der bestehende Gartenhintergrund die Stilreferenz. Die Einfassung bildet einen eigenen hohen Bogen. Der Hintergrund der Spielgrafik ist transparent.

Aus dem lokalen 887 × 1774 PNG wurde der Alpharand zugeschnitten und die Spielfassung auf 94 × 174 Pixel verkleinert. Das vollständige Original liegt lokal unter `.scratch/adventure-chat/evidence/23/garden-entrance-art-original.png`. Die veröffentlichte Spielfassung enthält die fertigen Pixel und benötigt keine Bilderzeugung beim Start. Die Figuren verwenden im Garten weiterhin 128 Pixel hohe Rahmen.

Für die Rückwand der Werkstatt wurde der Hintergrund mit durchgehenden Bodenfliesen übernommen. Die integrierte Bildbearbeitung hat die bestehende offene Tür als dunklen Durchgang mit sichtbarer Schwelle nachgezeichnet. So scheint in der Öffnung keine Mauer durch. Geschlossene Tür und offene Vorlage stammen aus Ticket 22. Die offene Spielfassung `workshop-door-open.png` wurde vom Original (793 × 1983) auf 40 × 100 Pixel zugeschnitten und skaliert. Original und Bildauftrag liegen lokal unter `.scratch/adventure-chat/evidence/23/`.

`workshop-gate-view.png` zeigt die Öffnung in der Rückwand hinter dem vorhandenen Gitter. Die integrierte Bilderstellung verwendete den Garten als Vorlage für Mondlicht und Pflaster und den Werkstatthintergrund als Stilvorlage. Die Spielgrafik wurde vom Original (1217 × 1293) auf 72 × 76 Pixel skaliert und liegt als gemeinsame Ebene hinter beiden Gitterzuständen. Das Original und der Bildauftrag liegen lokal im selben Belegordner.

## Hubtisch · Ticket 25

Die Tischplatte (112 × 24), das Gestell (112 × 92) und die beiden Pfeiltasten (je 27 × 28) sind neu gezeichnete Pixelgrafiken aus einfachen Formen in der Werkstattpalette. Sie wurden mit dem vorhandenen PNG-Helfer erzeugt und liegen fertig unter `assets/images/workshop-lift-*.png`. Es wurden keine Drittquellen oder neuen Abhängigkeiten verwendet.

## Sitzpose und Tafel · Ticket 26

Die beiden Tafelbilder (82 × 56) und die Sitz- und Gestenbilder für Mara und Bruno wurden lokal aus farbigen Pixelpolygonen neu gezeichnet. Haar, Kleidung und Farben orientieren sich an den vorhandenen Figuren. Die Sitzpose belegt einen 64 × 64-Rahmen, die Geste drei nebeneinanderliegende 64 × 64-Rahmen. Die fertigen PNGs liegen unter `assets/images/`. Für ihren Einsatz genügt der bestehende Renderer.

## Klingel in der Startlounge · Ticket 28

`lounge-bell-ready.png` und `lounge-bell-rung.png` sind lokal erstellte, transparente Pixelzeichnungen mit jeweils 32 × 51 Pixeln. Beide zeigen dieselbe Messingklingel auf einem Holzständer. Im gerufenen Zustand machen helle Striche den Wechsel sichtbar. Die fertigen PNGs gehören zum Weltpaket. Der Build benötigt keine zusätzlichen Werkzeuge.

## Nela und die Sprechphasen · Ticket 33

`nela.png` und `nela-wave.png` wurden lokal aus gezeichneten Pixelgruppen zusammengesetzt. Kupferfarbener Haarknoten, petrolfarbener Gehrock und Messinggürtel kennzeichnen Nela in Profil, Rückenansicht und Front. Die Gruppen sind direkt im 128er-Raster gezeichnet. Der gemeinsame Fußanker liegt auf derselben Linie wie bei den vorhandenen Figuren.

Die separaten transparenten `*-speech.png`-Blätter setzen Mundpixel in das passende Frame, auch für die Draufsicht von Mara und Bruno. Die bestehenden Grundgrafiken bleiben als Originale erhalten. Alle fertigen PNGs liegen unter `assets/images/`. Der Build benötigt keine weiteren Werkzeuge oder Abhängigkeiten.

## Der Schatz des Kapitäns · Ticket 35 · Inhalt 5.9.0

Die Werkstatt zeigt eine Schiffsmodellwerkstatt bei Nacht. Der neue Hintergrund `v2-workshop.png` und die transparente Werkbank `v2-workshop-bench.png` stammen aus der integrierten Bilderzeugung. Als Referenzen dienten die eigenen Raumgrafiken und für die Maße der bisher verwendete Gartentisch. Das 1672 × 941 große Hintergrundmotiv wurde für das Spiel auf 640 × 360 Pixel abgetastet. Der Wandabschluss liegt bei y = 104. Die Werkbank belegt wie der ursprüngliche Tisch 119 × 72 Pixel. Torblick, offene Tür und Garteneingang stammen weiterhin aus Ticket 23.

Auch die vier Laufblätter von Tilda und Joris stammen aus der integrierten Bilderzeugung. Die bisherigen Figuren gaben Raster, Blickrichtungen und Perspektiven vor. Tilda trägt eine Fliegerbrille und einen grünen Overall. Joris trägt eine blaue Wollmütze und gelbes Ölzeug. Die transparenten Originale mit 1448 × 1086 Pixeln wurden pro Pose auf den sichtbaren Bereich begrenzt, mit harter Alphakante ins 128er-Raster gesetzt und am unteren Bildrand ausgerichtet. Die Laufbilder belegen 125 sichtbare Pixel in der Seitenansicht und 120 in der Draufsicht. Die lokalen Ausgaben der Bilderzeugung liegen unter `.scratch/adventure-chat/evidence/35/originals/`.

Die folgenden Programme erzeugen die zusätzlichen Pixelzeichnungen mit Node und dem vorhandenen PNG-Schreiber. Die fertigen PNGs sind Teil der Welt. Spielstart und Build benötigen keine Bilderzeugung.

- `scripts/generate-workshop-props.mjs` zeichnet Tür, Tor, Tafel, Schalter, Stuhl und Hubtisch in Holz- und Messingtönen.
- `scripts/generate-crew-speech.mjs` zeichnet die Mundphasen für beide Ansichten der neuen Figuren. Die Rückenansichten bleiben frei.
- `scripts/generate-captains-chest.mjs` zeichnet die Kapitänstruhe mit Messingschloss, Goldener Ente und Wachsdose. Der Generator erzeugt auch weiterhin die älteren Zustände des Ruderschlosses.

### Stand, Schritt und Werkstattposen

Zwei weitere Vorlagen aus der integrierten Bilderzeugung zeigen alle vier Figuren mit nebeneinander stehenden Füßen in den drei benötigten Blickrichtungen. Die Vorlagen beruhen auf den vorhandenen Figuren und Nelas Stand als Haltungsreferenz. Die Rastermontage übernimmt in der großen Ansicht die Köpfe aus den bisherigen Laufbildern. Die Mundphasen sind passend zu den neuen Spalten angeordnet. In der Kartenansicht kommen die eigenen verkürzten Standposen zum Einsatz.

Spalte 0 zeigt den Stand, Spalten 1 und 3 die Schritte mit wechselndem Bein. Dazwischen liegt in Spalte 2 wieder die neutrale Haltung. Für einige Gegenphasen ist der Körper unterhalb des Kopfs gespiegelt. Die Spielgrafiken für Mara und Bruno heißen jetzt `v2-mara*.png` und `v2-bruno*.png`. Die ursprünglichen Lieferungen, ihre Spielkopien und das Wiederherstellungsskript der Tickets 16 und 19 bleiben unverändert.

Die Vorlage für die Sitz- und Schreibposen wurde anhand der neuen Standbilder erzeugt. Pro Figur liegt ein 64 × 64 großes Sitzbild vor. Die Position auf dem Stuhl berücksichtigt den Versatz zwischen Bedienpunkt und Sitzmitte. Die drei 64 × 64 großen Phasen der Tafelgeste zeigen die Figur von hinten, beim Anheben der Kreide und beim Zeichnen. Die Kreidespitze wurde nach dem Rastern als heller Pixelstrich ergänzt.

Die lokalen Vorlagen heißen `standing0.png`, `standing1.png` und `workshop-poses.png` im oben genannten Belegordner. Die fertigen Weltgrafiken sind eingecheckt. Alle Motive sind eigene Entwürfe. Es wurden keine Ausschnitte aus fremden Spielen oder zusätzlichen Bibliotheken eingebunden.

## Hafenpost und Wegweiser · Ticket 36 · Inhalt 5.10.0

Der nächtliche Hafen mit Steg, Segelschiffen und Turm ist ein eigener Entwurf aus der integrierten Bilderzeugung. Für `harbour.png` wurde das Bild mit 1672 × 941 Pixeln über die Pixelmitten ohne Glättung auf 640 × 360 abgetastet. Hafenmeister Knut entstand mit demselben Werkzeug. Nelas Figurenblatt diente als Vorlage für Posen und Raster. Die zwölf Posen des transparenten 1448 × 1086 großen Motivs wurden an den sichtbaren Kanten beschnitten, proportional auf 125 sichtbare Pixel gebracht und in 128 × 128 großen Feldern am Fußpunkt verankert. Das fertige Blatt `knut.png` bleibt einer Gesprächsfigur vorbehalten. Die beiden lokalen Vorlagen und die Rastermontage liegen unter `.scratch/adventure-chat/evidence/36/`.

Die Pixelzeichnungen der Rätsel verwenden den vorhandenen PNG-Schreiber. Zum Erzeugen im Projektverzeichnis jeweils `node` mit dem angegebenen Skript aufrufen. Die fertigen Grafiken gehören zum Weltpaket.

- `scripts/generate-post-gull.mjs` erzeugt die sieben früheren Zustände der Möwenszene mit Brief, Schale, Haube und Nachschubknopf. Die Grafiken bleiben im Paket.
- `scripts/generate-pneumatic-post.mjs` zeichnet den Versandautomaten mit den drei Zielbildern, Rückläufern und der Zustellbestätigung.
- `scripts/generate-foghorn.mjs` zeichnet das Nebelhorn mit undichter Rohrnaht, Wachsflicken und Tonsymbol. Der Generator erhält die früheren Korken- und Balgzustände. Automat und Horn teilen sich die Zeichenfunktionen in `scripts/pixel-art-raster.mjs`.
- `scripts/generate-beacon.mjs` zeichnet das dunkle Glas, die Schlafzeichen und das Leuchtfeuer mit Reflexen auf dem Wasser. Die Überlagerungen passen zu den Koordinaten der Hafenansicht.
- `scripts/generate-crew-speech.mjs` erzeugt zusätzlich das transparente Mundblatt des Hafenmeisters. Die Rückenansicht bleibt frei.
- `scripts/generate-regatta-items.mjs` zeichnet den Bootshaken an zwei Wandhaltern (22 × 86), den Messingschlüssel am roten Korkschwimmer (38 × 27) und den am Kai abgelegten Haken mit Wasserkringeln (100 × 70). Nach dem Aufheben des Hakens bleibt ein Stück Tau (`harbour-cleared-rope.png`, 25 × 13) auf dem Steg. Derselbe Generator zeichnet Inventarsymbole für Haken, Schlüssel und Wachsdose in je 32 × 32 Pixeln.
- `scripts/generate-workshop-props.mjs` ergänzt die beschriftete Tafel um eine Kreideskizze der undichten Rohrnaht und einer Dose Bienenwachs.
- `scripts/generate-quay-view.mjs` zeichnet das hölzerne Ankerschild an der Tür des Hafenhauses mit 34 × 29 Pixeln.
- `workshop-quay-view.png` zeigt den Abstieg im Hafenhaus. Die integrierte OpenAI-Bilderzeugung verwendete Hafen und Werkstatt als Ortsreferenzen für ein neues Treppenmotiv mit Steinbogen, Steg und Schiff. Das Bild wurde bikubisch auf 72 × 76 Pixel für die Öffnung hinter dem Gitter exportiert.

Die Pfeile und Zielnamen sind Zeichenoperationen des Canvas-Renderers. Das Spiel lädt keine weiteren Schriftarten oder Bilder von externen Quellen. Die bisherigen Vorlagen, Schemas und älteren Weltpakete bleiben unverändert.

### Talblick, 22.12.2026

`scripts/generate-panorama-path.mjs` zeichnet die beiden Ausläufer des Steinwegs als eigenständige transparente Bodengrafiken. `panorama-path-west.png` (400 × 61) liegt bei (0,299), `panorama-path-east.png` (338 × 61) bei (942,299). Die Tiefenposition 0 hält die Figuren vor den Steinen. `demo-combined.png` bleibt unverändert. Zwischen den beiden äußeren Anschlüssen bleibt das ursprüngliche Pflaster sichtbar.

### Küstentreppe, 22.12.2026

Der neue Hintergrund entstand mit der integrierten OpenAI-Bilderzeugung. Als Orts- und Stilreferenzen dienten die projektinternen Bilder `demo-combined.png` und `harbour.png`. Der Entwurf verbindet den beleuchteten Waldweg links oben über eine breite Steintreppe mit dem Steg rechts unten. Das 1672 × 941 große Generierungsergebnis wurde mit Nearest Neighbor auf das Spielraster von 640 × 360 Pixeln exportiert. Die transparente Vordergrundgrafik `coastal-steps-lantern.png` enthält die deckenden Originalpixel des oberen Laternenpfeilers, damit die Figur beim Abstieg dahinter vorbeigeht. Das Raum-YAML legt Position und Tiefenlinie fest. Keine Grafik aus einer Komplettlösung wurde verwendet.
