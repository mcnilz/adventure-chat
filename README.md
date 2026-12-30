# Adventure Chat
Arbeitsname, endgültiger Name offen.

## Zweck
Ein lokaler Multiplayer-Chat mit begehbaren Räumen und einem Browser-Raumeditor. Die aktuelle Projektübergabe steht in [active-state.md](active-state.md).

## Einstieg
1. [AGENTS.md](AGENTS.md): Arbeitsregeln und Lesereihenfolge.
2. [SPEC.md](SPEC.md): Umfang, User Stories und MVP-Abnahme.
3. [ARCHITECTURE.md](ARCHITECTURE.md): Technik und Zuständigkeiten.
4. [CONTENT-FORMAT.md](CONTENT-FORMAT.md): YAML und Bildressourcen.
5. [TESTING.md](TESTING.md): vorgeschlagene Testgrenzen.
6. [PLAN.md](PLAN.md): Abhängigkeiten und prüfbare Ergebnisse.
7. [SKILLS.md](SKILLS.md): Matt-Pocock-Workflow und Startprompts.
8. [active-state.md](active-state.md): aktueller Stand.
9. [GLOSSARY.md](GLOSSARY.md): gemeinsame Begriffe.
10. [Musik und Soundeffekte](docs/audio.md) mit Anleitung für Komposition, Werkzeugkette und Versionswechsel.

## Verwendung
Die lokalen Tickets unter [.scratch/adventure-chat/issues](.scratch/adventure-chat/issues/) dokumentieren Pakete und Abnahmen.

## Lokaler Start und Entwicklung (PowerShell 7)

### Voraussetzungen
- .NET 10 SDK
- Node.js 22, 24 oder 26 und npm für den Clientbuild

### 1. Client kompilieren
```powershell
cd src\AdventureChat.Client
npm ci --ignore-scripts
npm run build
npm run typecheck
npm run test:audio
cd ..\..
```

### 2. Projekt bauen und automatisierte Tests ausführen
```powershell
# Abhängigkeiten anhand der Lockfiles wiederherstellen und bauen
dotnet restore --locked-mode
dotnet build --no-restore

# Einmalig den zur Playwright-Version passenden Chromium installieren
pwsh tests\AdventureChat.E2ETests\bin\Debug\net10.0\playwright.ps1 install chromium

# Browser-Verhaltenstests (Playwright / NUnit) ausführen
dotnet test --no-build --no-restore
```

### 3. Server starten

#### A. Regulärer Spielmodus (Multiplayer-Chat)
Im regulären Spielmodus sind die Editor- und Autoren-APIs deaktiviert. Spieler können sich mit eigenem Namen in beliebige erstellte Räume einwählen, herumlaufen, chatten und Ausgänge benutzen.
```powershell
dotnet run --project src\AdventureChat.Server\AdventureChat.Server.csproj
```
Browser öffnen: `http://localhost:5000` (oder angezeigte Portadresse).

In der aktuellen Referenzwelt öffnet **Ton** rechts oben den Mixer. Musik und Soundeffekte sind anfangs ausgeschaltet. Beim nächsten Besuch übernimmt **Ton aktivieren** die gespeicherten Pegel und Schalter. Audio benötigt localhost oder HTTPS. Ohne Audio bleiben Laufen und Chat verfügbar.

Mit **Soundeffekte** hörst du deine eigenen Schritte. Auf dem Waldweg führt kurz vor dem Wegweiser eine schmale Lücke zwischen violetten Blumen und Fels vom Pflaster ins Gras. In der Lounge hörst du die Pendeluhr, wenn du hinter dem Tisch zwischen Bar und Sofa stehst.
Die gesamte Spieloberfläche einschließlich Chat passt sich bei kleinen Fenstern proportional an Breite und Höhe an. „Auf Fenstergröße“ oben rechts erlaubt zusätzlich das Vergrößern auf die verfügbare Browserfläche; „Normalgröße“ begrenzt wieder auf die bisherige Breite. Beide Modi passen sich bei Fenster- und Raumwechseln automatisch an; die Auswahl gilt bis zum Neuladen der Seite.
Ohne Weltparameter startet automatisch die Referenzwelt mit Lounge, Garten, Werkstatt, Hafen und dem Außenweg über den Hügel und die Küstentreppe. Das gilt auch beim Start der gebauten Anwendung. Im Projekt verwendet der Autorenmodus `worlds/reference`. Außerhalb des Projekts nutzt er die mitgelieferte Weltkopie. Explizite `World:Root`-/`World:Roots`-Angaben haben Vorrang. Ein ausdrücklich gesetztes `Content:Root` verwendet weiterhin den bisherigen Legacy-Inhaltsmodus.
Mit URL-Parametern direkt einsteigen: `http://localhost:5000?name=Guybrush&room=lounge`

#### B. Autorenmodus (Integrierter Raum- & Welteditor)
Im Autorenmodus ist der Editor unter `/editor.html` aktiv. Räume können visuell modelliert, begehbare Flächen und Hindernisse gezeichnet, Spawns und Ausgänge platziert sowie Hintergrundbilder verwaltet und hochgeladen werden.
```powershell
dotnet run --project src\AdventureChat.Server\AdventureChat.Server.csproj -- --authoring
```
Editor im Browser aufrufen: `http://localhost:5000/editor.html`

### 4. Kurzanleitung: Räume verbinden und Welt nutzen
1. **Ersten Raum erstellen:** Im Editor `➕ Neu` anklicken, ID vergeben (z. B. `hub`), Bodenfläche aufziehen, Startpunkt (`📍 Spawn setzen`) mit ID `entry` platzieren.
2. **Zweiten Raum erstellen:** `➕ Neu` anklicken, ID vergeben (z. B. `dungeon`), Bodenfläche aufziehen, Startpunkt mit ID `entry` und einen Spawn mit ID `from-hub` platzieren.
3. **Ausgang verknüpfen:** Im ersten Raum `hub` das Werkzeug `🚪 Ausgang setzen` wählen, Zielraum `dungeon` und Ziel-Spawn `from-hub` im Dialog auswählen und auf der begehbaren Fläche platzieren.
4. **Welt validieren:** Button `🌐 Welt prüfen` anklicken, um alle raumübergreifenden Referenzen und Erreichbarkeiten automatisch zu verifizieren.
5. **Gemeinsam betreten:** Server im Spielmodus starten und mit mehreren Browserfenstern unter `http://localhost:5000?room=hub` gemeinsam den Chat-Raum betreten und durch den Ausgang wechseln.

## Festgelegt und noch offen

Planungsannahmen: private Tests statt öffentlichem Dienst, ungefähr zehn gleichzeitige Besucher, Desktopbrowser mit Maus, Punktfigur für Wegfindung ohne Spielerkollision, flüchtige Sitzungen und Nachrichten. Diese Annahmen werden vor dem jeweiligen betroffenen Paket bestätigt. GitHub-Veröffentlichung ist eine spätere Option.


## Klang der Gezeiten (Ticket 56)

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root "$PWD/worlds/chimes" --authoring
```

Am [Glockenkai](worlds/chimes/rooms/quay.yaml) im Menü **Ton** Musik und Soundeffekte einschalten. **Schau an** auf den Vollmond rechts oben anwenden. Mit **Drücke** die Messingglocke links am Kai läuten. Durch die Tür links gelangt ihr zur zweiten Musikvariante in der Werkstatt. Im Editor unter **Raumklänge** könnt ihr [eigene WAV-Dateien zuordnen](CONTENT-FORMAT.md#raumklänge-ab-1250) und die Vorschau separat freigeben. Die [Hörprobe und Herkunft der vier Aufnahmen](docs/audio.md#klang-der-gezeiten) sind dokumentiert. Die Bilder stammen aus der [Referenzwelt](worlds/reference/ART-PROVENANCE.md).

## Solospiel speichern (Ticket 59)

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root "$PWD/worlds/crew" --urls http://127.0.0.1:54259
```

In **Knuts Hafencrew** als Solospieler den Bootshaken nehmen und **Speichern** wählen. Nach dem Neustart im selben Browserprofil unter derselben Adresse **Solo** und **Spielstand laden** wählen. Jeder Welt steht ein Platz zur Verfügung. Ein neues Spiel lässt diesen Platz unverändert. [Bedienung und Grenzen](docs/solo-save.md) erklären die Bindung an Browserdaten, Server und Weltfassung.

## Das Mondsegel (Ticket 54)

Am [Mondkai](worlds/sail/rooms/quay.yaml) zuerst **Öffne** auf das Rad am Mast anwenden. Das Segel bleibt eingerollt. Mit **Schau an** den Vollmond rechts oben betrachten und erneut öffnen. Mara oder Bruno hebt die Hand, während sich das Segel in drei Schritten entfaltet. **Schließe** holt es auch mitten in der Bewegung wieder ein.

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root "$PWD/worlds/sail" --authoring
```

Im Editor beim Mondsegel unter **Sichtbare Übergänge** die Bilder und Zeiten bearbeiten und in der Vorschau ausprobieren. Das Endbild gehört zum Zielzustand. Die [Formatbeschreibung](CONTENT-FORMAT.md#bildfolgen-für-objektübergänge-ab-1240) erläutert die Figurenbilder. Die fünf Segelbilder erzeugt [generate-sail.mjs](scripts/generate-sail.mjs). Hintergrund, Figuren und Gesten stammen aus der [Referenzwelt](worlds/reference/ART-PROVENANCE.md).

## Die Nachtfähre (Ticket 47)

Am [Fähranleger](worlds/ferry/rooms/quay.yaml) wartet Knut. Wählt **Rede** und klickt auf ihn. Fragt nach dem Weg zur Kartenstube, hakt zu der Uhr nach oder erkundigt euch nach dem Fahrpreis. Mit dem Textknopf unter dem Spielfeld, einem Klick ins Bild oder der Punkttaste geht es jeweils eine Seite weiter. Escape und **Gespräch beenden** brechen jederzeit ab. Bei der nächsten Ansprache beginnt Knut wieder mit der ersten Auswahl.

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root "$PWD/worlds/ferry" --authoring
```

Im Editor den Raum **Fähranleger** wählen und den Abschnitt **Gespräche** öffnen. Bei einer vorhandenen Figur könnt ihr Fragen, Themen, Ziele und zusätzliche Zeilen mit Sprecher bearbeiten. Die Vorschau verwendet auch ungespeicherte Texte. Das [Autorenformat 1.23.0](CONTENT-FORMAT.md#mehrstufige-gespräche-ab-1230) enthält ein kleines Beispiel mit Rückfrage. Alle neun PNGs der Nachtfähre stammen aus der [Referenzwelt](worlds/reference/ART-PROVENANCE.md).

## Knuts Hafencrew (Ticket 42)

In der [Bootswerkstatt](worlds/crew/world.yaml) braucht Knut den Bootshaken links an der Wand. Die sieben PNGs stammen unverändert aus der [Referenzwelt](worlds/reference/ART-PROVENANCE.md).

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root "$PWD/worlds/crew" --authoring
```

Wählt **Eigene Gruppe** und **Neue Gruppe gründen**. Im Spiel öffnet **Einladen** den Code. Gebt ihn nur an Personen weiter, die mitspielen dürfen. Jedes Mitglied kann ihn kopieren. Öffnet die gleiche Welt in einem zweiten Fenster und wählt **Eigene Gruppe** und **Mit Code beitreten**. Wer den Haken mit **Nimm** geholt hat, kann einem anderen Mitglied die Übergabe überlassen. Klickt **Gib**, den Haken im Inventar und dann Knut an.

Für einen späteren Wiedereintritt den Code vor dem Verlassen oder Neuladen aufbewahren. Bei automatischer Wiederverbindung verwendet der Client ihn direkt. Eine neue Gruppe beginnt mit eigenem Fortschritt. Nach 30 Minuten ohne Mitglieder, einem Serverneustart oder dem Speichern der Welt im Editor enden die betroffenen Partien. Die reine Vorschau hat ihren eigenen Stand.

Im Editor [Weltformat 1.22.0](CONTENT-FORMAT.md#gruppenpartien-ab-1220) und unter **Spieleinstieg** eine Vorauswahl für Solo oder Gemeinsam einstellen. Nach dem Speichern die Weltwahl neu laden. **Nur gemeinsam (Standard)** behält den klassischen Chat ohne Gruppenauswahl.

## Die letzte Möwenpost (Ticket 45)

In der [Hafenpost](worlds/post/world.yaml) hängt rechts am Regal ein Faltplan. **Schau an** öffnet ihn. Mit **Nimm** holt ihr den Brief bei der Möwe ab. Ein Rechtsklick auf den Fund öffnet ihn für euch. Klickt links auf den Brief und anschließend auf die Möwenpost, um ihn für alle zurückzugeben.

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root "$PWD/worlds/post" --authoring
```

Im Editor lässt sich ab [Format 1.21.0](CONTENT-FORMAT.md#dokumente-ab-1210) unter **Bilddetails** oder beim Inventargegenstand eines Objektzustands **Dokument zum Lesen** aktivieren. Jede Seite braucht Text, ein PNG oder beides. Die acht PNGs der Beispielwelt stammen unverändert aus der [Referenzwelt](worlds/reference/ART-PROVENANCE.md).

## Die Mondschleuse (Ticket 44)

Die [Beispielwelt](worlds/tide/world.yaml) zeigt Voraussetzungen für Aktionen ab Weltformat 1.20.0. Aus dem Projektverzeichnis lässt sie sich mit dem lokalen Editor starten.

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root "$PWD/worlds/tide" --authoring
```

Versuche im Schleusenhaus, das Gitter zu öffnen. Die erste fehlende Voraussetzung liefert einen Hinweis. Die Gezeitenuhr über dem Kraken oder der Mond am Kai verrät den Wasserstand. Die beiden Ventilhebel lassen sich in beliebiger Reihenfolge öffnen. Durch die linke Tür geht es zum Kai. Öffne das Gitter, gehe hindurch und benutze den Leuchtturm.

Im Editor im Schleusenhaus die **Mondschleuse** auswählen und bei **Öffnen** die Voraussetzungen bearbeiten. Die Position der Gruppen legt die Reihenfolge der Hinweise fest. In jeder Gruppe genügt eine Möglichkeit. Die Aktion vermittelt bei Erfolg die Erkenntnis `clear-passage`, die der Leuchtturm prüft. [Aufbau und Grenzen der Bedingungen](CONTENT-FORMAT.md#voraussetzungen-für-objektaktionen-ab-1200)

## Externes Weltpaket (Ticket 09)

Die Referenzwelt kann unabhängig vom Anwendungsverzeichnis kopiert werden:

```powershell
Copy-Item -Recurse worlds\reference C:\AdventureWorld
# Als Spielserver; für den lokalen Editor zusätzlich --authoring angeben
dotnet run --project src\AdventureChat.Server -- --World:Root C:\AdventureWorld --authoring
```

`world.yaml` bestimmt Welt-ID, Namen, Format- und Inhaltsversion sowie Start-Raum und Start-Spawn. `rooms/*.yaml` enthält das ausdrücklich zugeordnete Legacy-Raumformat `version: 1`; Bilder liegen unter `assets/images`. Der Server prüft alle Dateien beim Start und bricht bei Fehlern ab. Im Spiel erfolgt der Eintritt stets am festgelegten Startpunkt, auch nach Neustart oder Reconnect. Der Editor ist nur im lokalen Autorenmodus verfügbar und speichert im Weltordner. Laufender Spielzustand bleibt flüchtig.

**Solospiel ab Weltformat 1.18.0.** Im lokalen Editor das Weltformat 1.18.0 auswählen, unter **Spieleinstieg** die Vorgabe **Solo vorauswählen** oder **Gemeinsam vorauswählen** setzen und den Raum speichern. Anschließend die Weltwahl neu laden. **Nur gemeinsam (Standard)** lässt die Spielartenauswahl entfallen.

Im Solospiel gehört der Fortschritt zum jeweiligen Durchgang. Im selben Tab nach dem Neuladen die Welt, **Solo** und **Laufendes Spiel fortsetzen** wählen. Bei automatischer Wiederverbindung erfolgt diese Zuordnung direkt. Beide Wege führen am Start-Spawn mit dem bisherigen Fortschritt weiter. Ein duplizierter Tab kann eine aktive Partie nicht übernehmen. Dort **Neues Spiel** wählen. Ein neuer Solostart ersetzt die bisherige Wiederaufnahmemöglichkeit des Tabs für diese Welt.

Der Server hält eine getrennte Partie höchstens 30 Minuten ab Verbindungsende. Der Tab benötigt seinen lokalen Wiederaufnahmenachweis. Ein Serverneustart oder erfolgreiches Speichern eines Raums der betroffenen Welt beendet die flüchtige Partie. Die Editorvorschau bleibt getrennt.

Alternativ lassen sich mehrere Pfade als `--World:Roots:0 <Pfad> --World:Roots:1 <Pfad>` konfigurieren. Alle werden geprüft, doppelte Welt-IDs abgewiesen. `World:Root` steht, falls zusätzlich angegeben, an erster Stelle. Ohne Weltkonfiguration startet die Referenzwelt; mit ausdrücklich gesetztem `Content:Root` bleibt der bisherige lokale Betrieb mit URL-Raumwahl erhalten.

### In der Taverne starten

Lokal aus dem Projekt starten:

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root D:\adventure-chat\worlds\reference --authoring
```

Wähle die Referenzwelt und probiere Mara, Bruno, Tilda und Joris in der Vorschau aus. Gib deinen Namen ein und drücke im Namensfeld **Enter** oder klicke auf **Welt betreten**. Die Vorschau zeigt deine Figur vor dem Hintergrund des Startraums. Der Eintritt funktioniert auch, wenn das Vorschaubild gerade nicht lädt.

Klicke zum Laufen auf den Boden. Für ein Gespräch wählst du **Rede** und klickst dann auf Nela an der Bar. Die rechte Tür der Lounge führt in den Garten. Oben in der Mitte steht der aktuelle Raumname.

Türkise Pfeile markieren die offenen Ausgänge im Bild. Fahr mit der Maus darüber, um das Ziel zu sehen. Klicke den Pfeil direkt an. Gehen ist die Standardaktion. Halte die **Leertaste** im Spielfeld gedrückt, um alle sichtbaren Ausgänge zu beschriften. Goldene Rauten markieren dann Gegenstände und Sprechblasen stehen für Gesprächspartner.

Mit **Schau an** untersuchst du Gegenstände, Figuren, Ausgänge und Details im Bild. Probier auch die Pendeluhr neben der Bar. Sobald ein Verb türkis unterstrichen ist, kannst du es per Rechtsklick ausführen. Bei Figuren startet **Rede** ein Gespräch, bei Gegenständen und Inventarbildern zeigt **Schau an** die Beschreibung. Nur du siehst die Bemerkung deiner Figur. Bei einer erfolgreichen Zustandsänderung kommentiert sie das Ergebnis auch von selbst. Eine laufende Chatnachricht hat dabei Vorrang.

**Die Nachtregatta** beginnt bei Nela. Der Pokal ist eingeschlossen, am Kai fehlt der Schlüssel und das Nebelhorn gibt keinen Ton von sich. Sprich mit Ida oder Knut und sieh dir die Dinge an, die sie erwähnen. Wer ohne Lösung spielen möchte, kann direkt losgehen.

**Zum Hafen** kommst du vom Garten über Waldweg, Hügelpfad, Talblick und Küstentreppe. Die Abkürzung führt durch Idas Werkstatt oben im Hafenhaus. Die Schalter am Gitter und am Fuß der beleuchteten Treppe bedienen dasselbe Tor. Beide Wege funktionieren unabhängig vom Rätselstand.

Rechts neben den neun Verben sind acht Bildplätze in zwei Reihen. Ab dem neunten Fund blätterst du mit den Pfeilen links davon jeweils eine Reihe weiter oder zurück. **Nimm** legt einen Fund für alle in der Welt ab. **Schau an** und ein Klick auf sein Bild zeigen seine Beschreibung. Klickst du direkt auf den Fund, kannst du ihn am Ziel benutzen. Für eine Übergabe wählst du **Gib**, den Fund und die Figur. Ein geliehenes Werkzeug lässt sich am vorgesehenen Platz zurücklegen. **Esc** hebt die Auswahl auf. Die Funde bleiben nach einem Raumwechsel und beim Verlassen des Finders verfügbar.

Wenn der Lichtstrahl über das Wasser fällt, ist das Rennen gestartet. **Benutze** am leuchtenden Turm setzt die Geschichte für alle zurück.

Die Tastaturhinweise findest du als Tooltips am Eingabefeld und an der Aktionszeile. Mit **Enter** wechselst du vom Spielfeld in den Raumchat. Ein weiteres **Enter** sendet deine Nachricht. **Esc** bringt dich mit erhaltenem Entwurf zurück aufs Spielfeld. Wenn du im Verlauf nach oben scrollst, bleibt deine Leseposition auch bei neuen Nachrichten erhalten. **Zum Ende** bringt dich zurück zur neuesten Nachricht und lässt den Verlauf wieder mitlaufen.

Zum Prüfen der Verdeckung hinter den großen Tisch laufen: Lounge ungefähr (330,258), Garten (330,278). Die Tischplatte verdeckt die unteren Körperteile; bei (330,330) steht die Figur davor. Beide Seiten erreicht man über die freien Wege links und rechts. Mit D wird die Geometrie sichtbar. Im Editor dieselbe Welt wählen, beide Räume speichern/neuladen und dieselben Ziele im Vorschaumodus anklicken. Die Raumobjekte lassen sich über ihre Auswahlliste bearbeiten.

Lounge und Garten verwenden 640 × 360 Pixel und 128 Pixel hohe Figurenrahmen. Die Werkstatt zeigt die Figuren aus größerer Entfernung mit 64 Pixeln Rahmenhöhe. Alle vier spielbaren Figuren starten mit einem Schritt und stellen beim Anhalten die Füße nebeneinander. In der Kartenansicht verwenden sie eigene Bilder aus der Vogelperspektive.

Die Referenzwelt hat die Inhaltsversion 7.1.0 und nutzt das Weltformat 1.19.0. Die gelieferten Figuren- und Raumoriginale bleiben erhalten. [Bildherkunft und Bearbeitungen](worlds/reference/ART-PROVENANCE.md) beschreiben die verwendeten Spielgrafiken und die Unterschiede zum ursprünglichen [Design Guide](worlds/reference/design-guide/index.html).

**Erkenntnisse ab Weltformat 1.19.0.** Untersucht die Pendeluhr in der Lounge mit **Schau an** oder per Rechtsklick. Beim zweiten Blick erkennt auch eine andere Person im selben Durchgang den Takt wieder. Im Editor unter **Bilddetails** lässt sich mit **Erkenntnis festhalten** eine ID mit Folgetext eintragen. Jede Vorschau beginnt ohne Vorwissen.

Bei konfigurierten Weltpaketen erscheint im Spiel und im lokalen Editor zuerst die Weltwahl, auch bei nur einer Welt. Im Spiel führt „Zur Weltwahl“ aus der Sitzung zurück; anschließend lässt sich eine andere Welt betreten. Nach einem Verbindungsabbruch erfolgt der frische Eintritt in die zuletzt gewählte Welt am Start-Spawn. Ist diese Welt nicht mehr verfügbar, erscheint die Auswahl erneut. Bei Verbindungsverlust werden in diesem Modus keine lokalen Ersatzbewegungen berechnet.

Im Editor merkt die Seitenadresse die gewählte Welt als `?worldId=...`. Laden, Speichern, Validierung, Bilder und Vorschau beziehen sich auf diese Welt. „Zur Weltwahl“ wechselt die Welt über einen Seitenwechsel; bei ungespeicherten Änderungen warnt der Browser. Weltpakete werden weiterhin ausschließlich über Serverkonfiguration eingebunden; die Browseradresse enthält keine Verzeichnispfade.

Die öffentlichen Raumdaten liegen unter `/api/worlds/{worldId}/rooms/{roomId}`, Bilder unter `/world-assets/{worldId}/images/...`. Die bisherigen `/api/rooms/...`-Routen bleiben Zugänge zur ersten Welt beziehungsweise zum Betrieb ohne Weltpaket; der Mehrweltclient verwendet für Bewegung ausschließlich die an seine Sitzung gebundenen Hubbefehle. Autorenabfragen über `/api/editor/...` tragen `worldId` als Abfrageparameter; unbekannte Welt-IDs liefern 404. Die Autoren-Zugriffsbeschränkungen gelten unverändert.

Für YAML-Editoren das mit der Anwendung ausgelieferte `schemas/world/1.0.0/room.schema.json` lokal den Dateien `rooms/*.yaml` und `world.schema.json` dem Manifest zuordnen. Der Browsereditor schreibt beim Speichern eine lokale relative Schema-Zuordnung; Schema-Kommentare sind kein Laufzeitvertrauen. Bei übernommenen Dateien mit älteren Schema-Kommentaren kann die Zuordnung im Texteditor angepasst werden, ohne Raumdaten zu ändern. Die unveränderten Dateien aus `content/rooms` lassen sich durch Kopieren nach `rooms/` im Paket mit `roomFormat: legacy-1` verwenden, sofern die zugehörigen Bilder ebenfalls im Paket liegen.

Beispiel für VS Code mit installierter YAML-Erweiterung: Den externen Weltordner als Arbeitsordner öffnen und in dessen lokalen Einstellungen die beiden absoluten Schema-Dateipfade auf die eigene Installation anpassen:

```json
{
  "yaml.schemas": {
    "file:///D:/adventure-chat/src/AdventureChat.Server/bin/Debug/net10.0/schemas/world/1.0.0/world.schema.json": "world.yaml",
    "file:///D:/adventure-chat/src/AdventureChat.Server/bin/Debug/net10.0/schemas/world/1.0.0/room.schema.json": "rooms/*.yaml"
  }
}
```

Die Pfade sind Beispiele und müssen auf das lokal vorhandene Schema-Bündel zeigen. Die Referenzdateien enthalten bewusst keine vorrangigen Schema-Kommentare. Unveränderte alte Raumdateien können einen früheren Kommentar enthalten; für eine eindeutige Zuordnung in einem Texteditor gegebenenfalls dessen Schema-Pfad im Kommentar korrigieren. Das ändert weder Raumdaten noch die beim Server maßgebliche Legacy-Zuordnung.


## Kartenwelt (Format 1.1.0)

```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root D:\adventure-chat\worlds\map --authoring
```

In der Weltwahl „Kartenwelt“ betreten. Die beiden braunen Kartenorte führen links zur Taverne und rechts zum Garten; dort führt „Karte“ zurück. Die U-Hecke links der Mitte bildet eine begehbare Sackgasse. Die Hecken sind Hindernisse, die geschlossene Hecke rechts oben enthält ein unerreichbares Ziel. Der untere Durchgang an den langen Hecken ist nur 15 Raumpixel breit und bleibt für den Fußpunktvertrag zulässig.

Format 1.1.0 ergänzt optionale Raumfelder `perspective: adventure | top-down`, `actorHeight: 16..128` (logische Raumpixel, Standard 64) und `walkSpeed: 1..1000` (logische Raumpixel/s, Standard 130). Ohne Angaben bleibt bisheriges Verhalten erhalten. Der Fußpunkt ist der untere mittlere Anker des Figurenrahmens. Bildschirmskalierung passt nur die Anzeige an; Autorenmaßstab ändert weder Koordinaten noch Kollisionen. Kein Teilnehmerzoom und keine Kameraänderung.

Der Editor bietet die drei Eigenschaften und speichert sie nur in einem Weltpaket mit `formatVersion: 1.1.0` oder `1.2.0`. Ältere Pakete verweigern diese Felder verständlich. Für ein Upgrade das Manifest bewusst auf 1.1.0 setzen und den Server neu starten; der Editor ändert das Manifest nicht automatisch. Das neue Offline-Schema liegt unter `schemas/world/1.1.0/`; veröffentlichte ältere Schemas bleiben unverändert. `roomFormat: legacy-1` und `version: 1` bleiben das Grundmodell; das Manifest bestimmt das unterstützte Schema-Bündel.

Die einzige auswählbare Figur ist weiterhin die mitgelieferte Referenzfigur. Ihre Draufsicht ist direkt in Canvas gezeichnet, mit vier Richtungen und wechselnden Schritten. Sie benötigt keine externe Draufsichtdatei, die fehlen könnte. Weitere Figuren oder Grafikzuordnungen gibt es noch nicht. Unbekannte Perspektiven werden abgewiesen statt auf Adventure zurückzufallen.

Die Vorschau berechnet Wege für die aktuellen, auch ungespeicherten Raumdaten auf dem Server. Während der kurzen Anfrage bleibt die Figur stehen; die Vorschau ist keine Mehrteilnehmersitzung. Spiel und Vorschau verwenden denselben Renderer und dieselbe Raumgeschwindigkeit.

## Scrollwelt (Format 1.2.0)
```powershell
dotnet run --project src/AdventureChat.Server -- --World:Root D:\adventure-chat\worlds\scroll --authoring
```
Die Galerie und die Karte haben je 1280×360 Raumpixel, Hindernisse sowie Türen an beiden Enden. Goldene Türflächen wechseln zur anderen Darstellung.

Optionales Raumfeld (Format 1.2.0):
```yaml
viewport:
  width: 640
  height: 360
  scrollMode: horizontal
```
Breite und Höhe sind positive ganze Raumpixel; Höhe muss der Raumhöhe entsprechen. Ohne Feld bleibt der ganze Raum sichtbar. Kürzere Räume scrollen nicht. Die Kamera folgt nur der eigenen Figur außerhalb des mittleren Ruhebereichs von 35–65 %, ohne Nachschwingen; bei Eintritt wird der Spawn innerhalb der Grenzen zentriert. Es gibt keinen Zoom oder vertikales Scrollen.

Im Editor legt „Ausschnittsbreite“ das optionale Feld fest; leer entfernt es. „Ausschnitt verschieben“ bewegt ausschließlich die lokale Bearbeitungsansicht. In der Laufvorschau folgt die Kamera der Figur. Alle Geometriedaten und Eingabeziele bleiben Raumkoordinaten. Für bestehende Pakete Manifest bewusst auf 1.2.0 setzen und Server neu starten; alte Pakete lehnen das neue Feld ab.

Für einen neuen breiten Raum ein passendes PNG importieren und die bearbeitbaren Gesamtmaße auf dessen Pixelabmessungen setzen. Begehbare Flächen, Spawns und Türen mit dem verschiebbaren Ausschnitt platzieren; die Ausschnittsbreite bestimmt nur die Sicht, nicht die Raumgröße.

## Scrollen und Tiefe ausprobieren (Ticket 13)

In der Referenzwelt führt der Weg von der Lounge durch die rechte Tür in den Garten und über den Waldweg am rechten Gartenrand bei (624,330) bis zum Hafen. Die Koordinaten stehen [weiter unten](#wege-zum-hafen-in-der-referenzwelt).

In den beiden schematischen Welten erreichst du die Demo-Runde so.
- map: Karte → Garten → Demo-Ausgang unten auf dem Pflaster bei (420,344).
- scroll: Galerie → Demo-Ausgang bei (600,325).

1. **Kartenweg (tour-map):** 1280 × 360, Ausschnitt 640 × 360, feste Figurengröße. Von (36,325) nach (1264,315) und zurück laufen. Bei verschobenem Ausschnitt klicken; am rechten Schild geht es zum Hügelpfad, am linken zurück zur Ausgangswelt.
2. **Hügelpfad (tour-depth):** 640 × 360 ohne Scrollen. Von unten nach (320,140) und zurück laufen: oben halbe Größe, unten volle Größe. Weg und Bäume verengen/verkleinern sich nach hinten. Der rechte Pfeil bei (604,325) führt zum Panorama-Hügelweg.
3. **Panorama-Hügelweg (tour-combined):** 1280 × 360 mit Scrollen und Tiefe. (320,140) → (600,325) → (960,140) → (1244,325) laufen. Vorne/hinten und links/rechts vergleichen; zweiter Browser kann am anderen Ende bleiben. Rechts zurück zum Kartenweg, links zum Hügelpfad.

Im Editor dieselben Räume wählen, Tiefenwerte ändern, speichern/neuladen und Vorschau starten. Figurenfußpunkt, Namen, Chatblasen und ruhigen Größenverlauf beobachten. Menschliche Sichtabnahme bleibt separat.

Die obigen Wegkoordinaten gelten für die schematischen Welten map/scroll ab Inhaltsversion 1.1.1. Deren Demo-Hintergründe sind originale geometrische Pixelzeichnungen aus scripts/generate-depth-art.js, ohne externe Bildquellen. Erneut erzeugen: `node scripts/generate-depth-art.js`. Das Werkzeug schreibt ausschließlich in map/scroll und erzeugt keine Referenzgrafiken mehr. Kein zusätzlicher npm-Baustein.


### Wege zum Hafen in der Referenzwelt

Die Referenzwelt enthält die nächtlichen Stein- und Waldwege und eigene Draufsichten für alle vier spielbaren Figuren. Die Navigation folgt den sichtbaren Wegen.

| Raum | Erreichbare Prüfroute | Ausgang rechts |
| --- | --- | --- |
| Waldweg | (180,344) → (330,220) → (650,90) → (940,220) | (1264,198) zum Hügelpfad |
| Hügelpfad | (16,268) → (320,140) → (320,240) | (624,272) zum Talblick |
| Talblick | (64,348) → (165,227) → (600,325) → (1060,222) | (1264,348) zur Küstentreppe, (16,348) zum Hügelpfad |
| Küstentreppe | (43,135) → (260,222) → (580,330) | (626,330) zum Hafen, (12,135) zum Talblick |

Mit zwei Fenstern Mara und Bruno vergleichen, anhalten, in vier Richtungen laufen, bei verschiedenen Ausschnitten chatten und nach dem Scrollen ein sichtbares Wegziel anklicken. D schaltet die Geometrie ein. Im Editor dieselben Wege in einer separaten Weltkopie prüfen, speichern/neuladen und Vorschau starten. Die Karte verwendet 32px-Rahmen mit 30 sichtbaren Körperpixeln; die Hügel behalten Adventure-Figuren und den bestehenden Tiefenverlauf.

Vom Hafen führt der linke Rand des Kais bei (16,328) zum Fuß der Küstentreppe. Im Hof des Waldwegs führt der Pfeil unten zurück in den Garten. Originalquellen, fertige PNGs und Lieferbelege liegen unter `worlds/reference/design-guide/assets/tour-v3`. Wiederherstellen ohne Bilderzeugung: `pwsh scripts/build-reference-art.ps1`. Herkunft und Prüfgrenzen: [ART-PROVENANCE.md](worlds/reference/ART-PROVENANCE.md). Die endgültige gestalterische Sichtabnahme erfolgt am Spiel.

## Werkstatt mit zwei Spielern ausprobieren (Ticket 23)

Von der Lounge durch die rechte Tür in den Garten gehen. Die Holztür im efeubewachsenen Steinbogen rechts vom Gartentisch führt zur Werkstatt. Die linke Tür in der Rückwand der Werkstatt führt nach dem Öffnen zurück in den Garten. Die Werkstatttür lässt sich von beiden Seiten öffnen und schließen. Der Pfeil auf dem Pflaster rechts im Garten führt zum Waldweg.

1. Links in der Werkstatt **Ziehe** wählen und den Stuhl anklicken. Die zweite Figur kann ihn mit **Drücke** zurückstellen. Die Bodenfläche, die der Stuhl freigibt, ist wieder begehbar.
2. Die linke Tür in der Rückwand mit **Öffne** und **Schließe** bedienen. Anschließend durch die offene Tür in den Garten zurückkehren. Schließt die andere Figur die Tür früh während der Annäherung, hält die laufende Figur in der Werkstatt an.
3. **Benutze** wählen und den Torschalter links vom Gitter anklicken. Per Klick gelangst du durch das Tor und über die Hafentreppe an den Kai. Der Schalter unten am Kai öffnet und schließt das Gitter ebenfalls. Für die Sicherheitsprobe klickt eine Figur bei offenem Tor auf den Boden am rechten Rand der Torschwelle bei `(389,115)`. Die andere betätigt den Schalter. Tor und Schalter behalten ihren Zustand und die bedienende Figur sieht den Grund als Sprechblase. Geht die erste Figur ein Stück zurück auf `(389,159)`, kann die andere das Tor schließen. Mit **Schließe** auf dem oberen Gitterrahmen lässt sich das Tor ebenfalls schließen. Der Schalter geht dabei auf Aus. `D` zeigt die Laufgeometrie.

Im Editor der separat gestarteten Weltkopie **Werkstatt** wählen. In der Objektliste stehen die Bedienpunkte, die Stuhl- und Türzustände sowie die Verknüpfung der beiden Torschalter mit dem Hafentor. Über **Vorschauverb** lassen sich dieselben Aktionen und Raumwechsel ausprobieren. Für eine Sicherheitsprobe allein mit **Gehe zu** zum freien Platz rechts unterhalb des Stuhls bei `(222,230)` laufen. Von dort **Ziehen** wählen und den Stuhl anklicken. Er bleibt stehen, weil er die Vorschaufigur überdecken würde. Der Vorschauzustand bleibt in der Vorschau. Beim Neustart der Welt gelten wieder die Anfangszustände.

## Hubtisch in der Werkstatt (Ticket 25)

Mit **Drücke** oder **Benutze** auf die grüne oder rote Pfeiltaste an der rechten Rückwand klicken. Beide Tasten bewegen dieselbe Tischplatte. Im Editor unter **Werkstatt → Hubtischplatte → Sichtbare Übergänge** lassen sich die zwei Richtungen einzeln bearbeiten. Die Referenzwelt 5.0.1 verwendet dafür Weltformat 1.9.0. Herkunft der Grafiken und Abnahmeschritte stehen in der [Grafikdokumentation](worlds/reference/ART-PROVENANCE.md) und in [Ticket 25](.scratch/adventure-chat/issues/25-object-state-transitions.md).

In der Werkstatt lässt sich der Stuhl mit **Ziehe** vom Tisch rücken. Danach setzt **Benutze** die Figur am Stuhl direkt hin. Ein neuer Gehauftrag beendet die Pose. **Benutze** an der Werkstatttafel links an der Rückwand zeigt eine kurze Handbewegung, gefolgt von der Skizze der undichten Rohrnaht. Im Editor stehen beide Zuordnungen unter **Aktionen → Figurenanimation**. Die Referenzwelt 5.1.1 verwendet dafür Weltformat 1.10.0. [Ticket 26](.scratch/adventure-chat/issues/26-character-animations-for-object-actions.md)

In der Startlounge mit **Rede** auf Nela links vom Einstieg klicken. **Drücke** auf der Messingklingel rechts neben ihr schaltet eine neue Frage frei und ändert ihre Antwort auf **Wer bist du?**. Ein zweites Drücken setzt die Klingel zurück. Die Raumvorschau hat einen eigenen Klingelzustand. Die Bedingungen stehen in der Raum-YAML der Referenzwelt. [Autorenformat 1.12.0](CONTENT-FORMAT.md#zustandsabhängige-gespräche-ab-1120)
