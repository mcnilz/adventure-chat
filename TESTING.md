# Qualität und Testgrenzen

Für [Ticket 56](.scratch/adventure-chat/issues/56-audio.md) prüfen die Serverfälle in `PackageAudioTests` Versionsgrenzen, Zuordnungen und WAV-Dateien. Die Browserfälle beobachten die tatsächliche Medienwiedergabe bei zwei Teilnehmern, zwei Paketen mit gleichnamigen Räumen und Dateien, Raumwechsel, Wiederverbindung, verweigerter Wiedergabe und verspätet abgeschlossenen Gesten. `PackageAudioEditorTests` deckt die getrennte Vorschau nach Speichern und erneutem Laden ab. Für die Klangwirkung bleibt die [Hörprobe](docs/audio.md#klang-der-gezeiten).

Für [Ticket 59](.scratch/adventure-chat/issues/59-continue.md) prüft `SoloSaveTests` einen Neustart von Chromium mit persistentem Profil und des ASP.NET-Hosts auf gleicher Adresse. Hinzu kommen beschädigte und fremde Spielstände, Versions- und Raumwechsel, Überschreibschutz, ausgefallener Browserspeicher und die Abgrenzung zu gemeinsamen Partien.

Für [Ticket 54](.scratch/adventure-chat/issues/54-animation.md) prüft `FrameTransitionTests` unter anderem fehlende Bilder, Figurenraster, Zeiten, Versionsgrenzen und den Fortschritt bei späterem Beitritt. `SailTests` vergleicht sichtbare Canvas-Pixel mit dem Segel und jeder zugehörigen Figurenpose und prüft Ablehnung, Ziel und Unterbrechung. `TransitionFramesEditorTests` prüft Reihenfolge, Dauer und Figurenbilder über Speichern und Neuladen sowie die getrennte Vorschau in einer anderen Welt. Die visuelle Wirkung bleibt Teil der manuellen Abnahme.

Für [Ticket 47](.scratch/adventure-chat/issues/47-dialogue.md) prüfen die Serverfälle in `DialogueTopicTests` u. a. Ziele, Erreichbarkeit, ausgeschlossene automatische Schleifen, Limits und veraltete Auswahlen. Die gleichnamigen Browserfälle prüfen zwei Personen bei derselben Figur, Sprecherwechsel, lange Zeilen, Rücksprung, Ende, Escape und Raumwechsel. `DialogueTopicsEditorTests` prüft eine zweite Welt mit Formatwechsel, Speichern, Neuladen und isolierter Vorschau.

Für [Ticket 42](.scratch/adventure-chat/issues/42-groups.md) prüfen `GroupEntranceTests` drei getrennte Browserkontexte, zwei Gruppen, die Übergabe an Knut, den Wiedereintritt, die Ablehnung eines falschen Codes, eine unterbrochene Verbindung und die Editorvorschau. `GroupRunHubTests` prüfen Beitritt und Chat über SignalR sowie die Formatgrenzen, Ablaufzeit und das Zurücksetzen über den öffentlichen Laufzeitkatalog mit kontrollierter Uhr.

Für [Ticket 45](.scratch/adventure-chat/issues/45-documents.md) prüfen `DocumentContentTests` die Welt- und Speichergrenzen einschließlich ungültiger Seiten, fehlender Bilder und älterer Versionen. `DocumentReaderTests` prüfen im Browser zwei Leser, kleine Fenster, Escape, Raumwechsel und Rückgabe eines Funds. `DocumentEditorTests` prüfen die Eingabe, das Speichern, erneutes Öffnen und eine getrennte Vorschau. Die Lesbarkeit der gewählten Inhalte bleibt Teil der Sichtabnahme.

Neue Testgrenzen vor dem jeweiligen Paket bestätigen lassen. Die für Ticket 08 bestätigten Grenzen stehen im Ticket.

| Öffentliche Grenze | Beobachtungen | Was sie nicht absichert |
| --- | --- | --- |
| Browserbedienung | Klickbewegung, Figuren, Chat, Übergänge, Editor speichern/öffnen | alle numerischen Sonderfälle und manipulierte Nachrichten |
| Öffentliche Raumkommandos über echten Server/SignalR | ungültige Ziele, Identitätsbindung, Reihenfolge, Raumisolierung, Reconnect | tatsächliches Pixellayout |
| Öffentlicher Inhalte-Lade-/Speicherzugang | fehlerhafte YAML-Daten, kaputte Referenzen, Dateischutz | subjektive Bedienqualität |

Keine zusätzliche öffentliche Test-API nur zum Auslesen privater Felder anlegen. Falls Wegfindung separat schwer zu prüfen ist, eine fachliche Modulgrenze für Routenberechnung begründet vorschlagen und bestätigen lassen.

## Vorgehen
Ein beobachtbares Verhalten wählen, zunächst fehlschlagenden Test nachweisen, minimal implementieren, nächstes Verhalten. Keine Sammlung hypothetischer Tests vor der Implementierung. Strukturverbesserungen im Review durchführen und danach betroffene Checks erneut ausführen.
Typechecking und betroffene Tests laufend; vollständige einschlägige Suite am Paketende. Keine unnötige Wiederholung ohne neue Änderung oder Fehler.
Automatisierung für fachliche Regeln und Mehrbenutzerzustand; manuelle Prüfung für Bewegungsgefühl und Editorbedienung. Neue Tests müssen vor der Implementierung des betreffenden Verhaltens scheitern können.

## Werkzeuge – Vorschläge
.NET: NUnit, ohne FluentAssertions. Browser: Playwright für zwei isolierte Kontexte und Editorablauf. Keine zusätzliche TS-Unit-Testplattform ohne konkreten Bedarf. Versions-/Lizenzprüfung dieser Testwerkzeuge gehört vor ihre Aufnahme.

## Kritische Szenarien

Für den bestätigten Nachtrag zu Ticket 39 beobachtet `AudioEnvironmentTests` die öffentlichen `playSfx`-Aufrufe samt Ausklang und Zeitabständen, Worklet-Diagnosen und das Signal bei stummgeschalteter Musik. Die Tests prüfen auch eine gleichzeitige Aktion, die Unterbrechung des Audiokontexts und einen abgewiesenen Schritt. Die Materialwechsel erfolgen per Canvas-Klick auf dem Waldweg und am Hügelpfad. Zwei Browser prüfen die lokale Begrenzung. Der öffentliche Mixer prüft die Freigabe der Plätze bei 44,1 und 48 kHz. `ReferenceTourArtTests` prüft den Zugang zur Wiese und ausgesparte Kulissen. Die Klangbalance erfordert weiterhin eine Hörprobe.

Ticket 39 verwendet die freigegebenen öffentlichen ChipCadence- und Browsergrenzen. `npm --prefix src/AdventureChat.Client run test:audio` prüft YAML, PCM, Szenenwechsel, Marker, Takt, Einschübe und Schleifen im öffentlichen Mixer. `GameAudioTests` und `AudioControlsTests` prüfen das ausgelieferte Spiel mit echten Serverkommandos, zwei Browsern, Wiederverbindung, schneller Folge von Raumsnapshots und Fehlerfällen. Die Testseite beobachtet den öffentlichen Player und das Signal über einen Web-Audio-Analyser. Der Anwendungscode braucht keine Testzugriffe. Klangfarbe, Lautheitsempfinden, Übergänge auf Lautsprechern und der Eindruck nach vielen Schleifen erfordern eine Hörprobe.

Für Ticket 18 am 09.11.2026 mit „ja genau“ bestätigt: bestehende öffentliche Browser-/Canvasgrenze für Gesamtoberfläche bei 1280×480, 640×360, 800×900 und 1920×1080. Sichtbare Außenkanten, proportionaler Maßstab, Standardbegrenzung, Umschalten und Resize in beiden Modi, reale Klickbewegung, Chat und Raumwechsel; bestehende Scrolltests als Regression. Lesbarkeit und Pixelartwirkung bleiben menschliche Sichtabnahme. Keine zusätzliche Test-API und keine Änderung der Formatgrenzen.

- Nicht rechteckiger Weg mit Hindernis, unerreichbares Ziel, Zieländerung während Bewegung.
- Identische logische Zielposition bei unterschiedlichen Browsergrößen.
- Zwei Teilnehmer, Raumwechsel während Chatversand, Verlassen/Verbindungsabbruch.
- Manipulierter Absender, fremde Raum-ID, unmöglicher Übergang und Nachrichtenflut.
- Reconnect-Snapshot ohne Doppelgänger; alter Zustand überschreibt keinen neuen.
- Ungültiges Polygon, fehlendes Bild, ungültiger Zielspawn, doppelte YAML-Schlüssel.
- Atomare Speicherung, erneutes Öffnen nach Serverneustart, Pfad außerhalb des Projektordners abweisen.
- Chattext mit HTML-Zeichen bleibt lesbarer Text und führt nichts aus.

## MVP-Demo
Zwei Räume im Editor neu erstellen und nach Neustart laden. Zwei Browser betreten dieselbe Welt, laufen, chatten und wechseln Räume. Eine Verbindung trennen und erneut verbinden. Anschließend Raumdatei im YAML-Editor mit zugeordnetem Schema bearbeiten und Fehleranzeige prüfen.
Aktuelle tatsächliche Testläufe und Einschränkungen stehen im aktiven Ticket und in `active-state.md`.

## Grenzen für 09–13
Für 09 bestätigt: öffentliche Lade- und Dateisystemgrenze mit temporären Welten, bestehende Editor-/HTTP-Grenze und Browserablauf. Für 10 sind seit 02.11.2026 die öffentlichen Sitzungs-/Hub- und Inhaltsgrenzen sowie Browserabläufe bestätigt: identische lokale IDs und Bildpfade, getrennte Gruppen und Chatverläufe, Weltwahl und Wechsel, Reconnect, Editor-Speichern und Bild-/Vorschauzuordnung. Unveränderte ältere Formatfixtures prüfen zugesicherte Semantik und veröffentlichte Schemas. Visuelle Abnahme ergänzt die Automatisierung. Grenzen für 11–13 bleiben vor Umsetzung zu bestätigen; konkrete Fälle und tatsächliche Nachweise stehen im jeweiligen Ticket.

Für Ticket 11 am 04.11.2026 bestätigt: öffentliche Inhalts-Lade-/Speichergrenze, serverseitige Bewegungs-/Raumwechselgrenze und bestehende Renderer-/Browsergrenzen. Konkrete Fälle und Grenzen im Ticket 11; keine privaten Schritte der Wegfindung testen. Richtungen, Stand-/Schrittzustand, feste Größen und Fußpunkt werden zusätzlich über die öffentliche Canvas-Darstellung geprüft.

Für Ticket 12 am 04.11.2026 bestätigt: öffentliche Kamera-/Koordinatenberechnung, bestehende Renderer-/Browser-/Editorgrenzen sowie öffentliche Weltlade-/Speichergrenze und Serverbewegung als Regression. Sollwerte prüfen Ruhebereich 35–65 %, beide Ränder, Spawnzentrierung, kurzen Raum und CSS-Skalierung. Browser prüfen getrennte Ausschnitte, Chat, Türen, Wechsel und frischen Eintritt. Editor prüft nach Verschiebung gespeicherte Raumkoordinaten. Automatisierung ersetzt keine manuelle Bewertung von Bewegungsgefühl und Editorbedienung. Konkrete Nachweise im Ticket 12.

Für Ticket 14 am 04.11.2026 bestätigt: öffentliche Weltlade-/Inhaltsgrenze, Sitzungs-/Hubgrenze und Browser-/Canvasdarstellung einschließlich gemeinsamer Editor-Vorschau. Fälle: gültige und ungültige Kataloge/Pfade/PNGs/Raster, Weltisolation bei gleichen IDs und Pfaden, zwei Browser mit Name und Figur, Raum-/Weltwechsel und echter Reconnect, beide Raster in allen Richtungen und Stand/Lauf, fehlendes Bild ohne Absturz, unveränderte ältere Fixtures. Keine privaten Rendererfelder. Sichtprüfung der tatsächlichen Figuren bleibt menschliche Abnahme; Integration der Referenzgrafiken folgt erst in Ticket 16.

Für Ticket 15 am 04.11.2026 bestätigt: öffentliche Inhalts-Lade-/Speichergrenze, Editorbedienung und öffentliche Canvas-/Browserdarstellung. Objektvalidierung, PNG/Pfade, Transparenz, davor/dahinter/Gleichstand, mehrere Figuren, Figurengrößen, Kamera und Editor-Roundtrip; Navigation und unveränderte ältere Fixtures als Regression. Maskenkanten und Bediengefühl bleiben menschliche Abnahme. Konkrete Nachweise im Ticket 15.

Für Ticket 13 am 09.11.2026 mit „ja ok“ bestätigt: öffentliche Skalierungs-/Canvasdarstellung, Inhaltsvalidierung und Snapshot, Editor-Speicherung und Browserabläufe. Endpunkte, Zwischenwert einschließlich Bruchteilen, Begrenzung, Defaults und ungültige Werte; ältere unveränderte Fixtures, unterschiedliche Kameraoffsets/Fenstergrößen, zwei Teilnehmer und erreichbare Demo-Szenarien. Automatisierung ersetzt keine Sichtabnahme der räumlichen Gestaltung und des Bewegungsgefühls.

## Grenzen für 20–23

Ticket 21 am 12.11.2026 mit „ja“ für die im Paketvorschlag genannten Entscheidungen und öffentlichen Grenzen bestätigt: Inhalte-Laden/Speichern, echte Bewegungs-/Aktions-/Übergangskommandos und Browser/Canvas samt isolierter Editorvorschau. Fußpunkt einschließlich Sperrrand; mindestens ein zuvor erreichbarer lokaler Sicherheitsanker; blockierten vorgesehenen Spawn ablehnen; gültigen Umweg oder sicheren Stopp ohne automatische Fortsetzung. Konkrete Fälle und tatsächliche Belege im Ticket 21. Keine neue öffentliche Geometrie-Testgrenze und kein Nachweis globaler Weltlösbarkeit.

Ticket 20 wurde am 12.11.2026 einschließlich der unten genannten Grenzen bestätigt. Die Grenzen der weiteren Pakete bleiben vor ihrer Umsetzung zu bestätigen.

Ticket 22 wurde am 19.11.2026 für Browser/Canvas und Editor sowie die öffentlichen Inhalts- und SignalR-Grenzen bestätigt. Die Browserabläufe prüfen Verben mit zwei Spielern, Speichern und Neuladen von Zuständen, Aktionen und Verknüpfungen, einen ausdrücklich gewählten Formatwechsel mit Fehlerfällen sowie isolierte Vorschauaktionen und Raumwechsel. Bediengefühl und Satzverständlichkeit bleiben menschliche Abnahme.

Ticket 23 wurde am 20.11.2026 für öffentliche Inhalts- und Navigationsprüfungen und echte Browserabläufe in einer isolierten Referenzweltkopie bestätigt. Dazu gehören Gegenaktionen mit zwei Teilnehmern, Wegsperren, Laufstopp, sichere Ablehnung, späterer Eintritt, Raumrückkehr, Wiederverbindung, Weltneustart und Speichern, Neuladen und Aktionen im Editor. Alte Referenzfixtures, Tour und Weltisolation laufen als Regression mit. Grafik und Bediengefühl bleiben menschliche Abnahme.

Für Ticket 26 sind Inhaltsvalidierung, Speichern und Neuladen im Editor, die öffentlichen Raumkommandos und echte Browserabläufe mit zwei Teilnehmern bestätigt. Geprüft werden der gewählte Bedienpunkt, Blickrichtung, Pose und Geste im Canvas, Platzkonkurrenz, Abbruch und sichtbare Objektwirkung beim späteren Eintritt. Die Lesbarkeit der Geste und das Bediengefühl bleiben menschliche Abnahme.

Für Ticket 27 wurden am 21.11.2026 die öffentlichen Inhalts- und Browsergrenzen bestätigt. Fälle sind die Validierung und das Speichern von NPCs mit Katalogverweisen, die Regressionsprüfung mit älteren Referenzfixtures sowie browserseitig zwei unabhängige Gespräche, Reichweite, Abbruch, Raumrückkehr und Trennung vom Raumchat. Die visuelle Einbindung der Figur und die Bedienung bleiben menschliche Abnahme.

Für Ticket 28 wurden am 21.11.2026 Laden und Speichern mit Objekt- und Zustandsverweisen, unveränderte ältere Referenzfixtures, eine veraltete Auswahl nach der Aktion eines zweiten Besuchers sowie die getrennte Editorvorschau bestätigt. Die Browserprüfung deckt auch die Reihenfolge passender Antworten und den Ausstieg bei leerer Auswahl ab.

Für Ticket 29 wurden am 22.11.2026 die öffentliche Lade- und Speichergrenze, unveränderte ältere Referenzfixtures und Browserabläufe mit zwei Besuchern sowie die isolierte Editorvorschau bestätigt. Die Fälle decken Wegpunktreihenfolge, Lauf- und Standphasen, späteren Eintritt, Wegsperre, Gespräche und anschließendes Weiterlaufen ab. Das Bewegungsgefühl wird bei der manuellen Abnahme geprüft.

Für Ticket 30 wurden am 22.11.2026 die öffentliche Lade- und Speichergrenze samt älteren Referenzfixtures sowie Browserabläufe mit zwei Besuchern bestätigt. Geprüft werden Zustimmung, sichtbarer Laufabstand, private Erläuterungen, Raumwechsel, dynamische Ausgangssperren, Abbruch, Wiederverbindung und die Rückkehr zu Laufen und Chat. Das Bewegungsgefühl bleibt menschliche Abnahme.

| Paket | Vorgeschlagene öffentliche Grenzen / Schwerpunkt | Ausdrückliche Grenze |
| --- | --- | --- |
| [20](.scratch/adventure-chat/issues/20-shared-object-actions.md) | Inhalts-Laden/Speichern, echte SignalR-Kommandos, Browser/Canvas: reversible Zustände, atomare direkte Wirkungen, Konkurrenz, Snapshots, Weltisolation, Neustart | Keine privaten Sperren/Zustandscontainer testen; keine Script-Ausführung oder Persistenz zusichern. |
| [21](.scratch/adventure-chat/issues/21-state-dependent-navigation.md) | Inhaltsgrenze und öffentliche Bewegungs-/Aktions-/Übergangskommandos: dynamische Sperren, Fußpunkt, lokale Sicherheitsanker, laufende Wege und Mehrfachänderungen | Sicherheitsankerdefinition und Toleranzen vor Umsetzung bestätigen. Kein Beweis globaler Welt-/Rätsellösbarkeit oder kontinuierlicher Möbelphysik. |
| [22](.scratch/adventure-chat/issues/22-verbs-and-interaction-editor.md) | Browser/Editor, öffentliche Speicher-/Hubgrenzen: Satzbildung, echte Verbwahl, Roundtrip, Vorschauisolation, Referenzen, explizite Formatwahl, Skalierung | Keine neue Test-API; Bediengefühl und Satzverständlichkeit bleiben menschlich. |
| [23](.scratch/adventure-chat/issues/23-interactive-reference-examples.md) | Echte Referenzabläufe in isolierter Weltkopie: zwei Spieler, späterer Eintritt, Tür/Stuhl/Schalter/Tor, Navigation, Editor, Reconnect/Neustart | Grafik-/Szenenwirkung bleibt menschliche Abnahme; keine bestehenden Abnahmewelten oder eingefrorenen Fixtures ändern. |
| [25](.scratch/adventure-chat/issues/25-object-state-transitions.md) | Am 20.11.2026 bestätigt. Inhalte laden und speichern, Editor und Vorschau, Browser/Canvas mit zwei Teilnehmern und späterem Eintritt. Beide Richtungen, konkurrierende Bedienung, sichere Ablehnung und ältere unveränderte Referenzfixtures. | Lesbarkeit der Bewegung bleibt menschliche Sichtabnahme. |
| [32](.scratch/adventure-chat/issues/32-object-triggered-npc-reactions.md) | Am 22.11.2026 bestätigt. Öffentliche Inhalts-, Editor- und Sitzungsgrenzen sowie zwei Browser. Explizite Aktion, gültige und ungültige Verweise, konkurrierende Aktionen, blockiertes Ziel, Vorrang, Patrouillen, isolierte Vorschau und ältere unveränderte Referenzfixtures. | Sichtbarkeit von Nelas Lauf und Ankunft am Lounge-Eingang bleibt menschliche Abnahme. |
| [33](.scratch/adventure-chat/issues/33-speaking-animations-and-npc-art.md) | Am 22.11.2026 bestätigt. Öffentliche Inhalts- und Canvasgrenze mit zwei Besuchern, getrennten Dialogen, Raumchat, Führungsblasen, Stand und Bewegung, Überspringen, Abbruch und isolierter Vorschau. Ältere Referenzfixtures bleiben unverändert. | Erkennbarkeit in Spielgröße, Natürlichkeit und Stiltreue werden manuell abgenommen. |
| [34](.scratch/adventure-chat/issues/34-game-ui-polish.md) | Browser und Canvas für Welt- und Figurenwechsel, Bildausfall, kleine Fenster, Raumwechsel, Dialog und Führung. Zwei Sitzungen prüfen Tastaturfokus, Chatentwurf und Leseposition bei neuen Nachrichten. | Spielgefühl, Lesbarkeit und Stil bleiben Teil der Sichtabnahme. |
| [35](.scratch/adventure-chat/issues/35-captains-treasure.md) | Private Beobachtungen, Zielmarkierungen und Fokus im Browser. Zwei Sitzungen prüfen das Truhenrätsel mit Fehlversuch und Neustart. Idas Ruderhinweis, Bauplan und Figurenposen werden in der Referenzwelt geprüft. Canvas-Prüfungen decken die vier Figuren in beiden Perspektiven und allen Blickrichtungen ab. Sie vergleichen den ersten Schritt, das Umlenken und das Anhalten. Eine verzögerte fremde Figurengrafik darf weder die Kreidegeste noch die Aktion blockieren. | Stil, Humor, Rätselschwierigkeit und Bewegungseindruck bleiben Teil der Sichtabnahme. |
| [36](.scratch/adventure-chat/issues/36-gull-mail.md) | Canvas und Browser prüfen Wegweiser, deren Freigabe und Hervorhebung sowie das Kamerascrolling. Zwei Spieler prüfen Friedas Ablenkung, den Brief, die gemeinsame Startfolge und das Tor zwischen Werkstatt und Hafen. Der zweite Durchgang prüft Knuts Dialoge, Fehlversuche, die Priorität des Chats und den nächsten Lauf. Alle Wegweiser nennen den Zielraum. Am Ziel liegt der Rückweg am nächsten zum Ankunftspunkt. Der Weltlader prüft Inhalt und Figurenkatalog. Die Wegfindung erreicht das Pflaster unter der zweiten Laterne und schließt die Lampenfüße aus. Chromium erfasst die Gehfläche im Hof, in der Kurve und am rechten Ausgang. | Verständlichkeit der Hinweise, Humor und optische Einbindung bleiben Teil der Sichtabnahme. |

Bei jedem Formatpaket unveränderte ältere Schemas/Teilschemas und Referenzfixtures samt zugesicherter alter Semantik prüfen. Neue Daten nur in neuen Testwelten beziehungsweise temporären Kopien. Typcheck/Build und vollständige einschlägige Suite gehören zur späteren Umsetzung, wurden für diesen reinen Planungsauftrag nicht ausgeführt. Detaillierte Fälle und offene Entscheidungen stehen in den Tickets.

## Bestätigte Nacharbeit 35/36 vom 22.12.2026

- Öffentlicher Weltlader und Editor-API prüfen Formatwechsel, referenzierte Bilder, eindeutige Quellen und Benutzungsaktionen, Speichern und isolierte Vorschau.
- Echte SignalR-Verbindungen prüfen Raumwechsel, Wiederverbindung, entzogenes Werkzeug bei verzögerter Aktion und atomaren Verbrauch. Der Server nimmt den Bestand aus den Weltzuständen.
- Chromium prüft neun Verben, Auswahl und Abbruch, Rechtsklick und farbliche Hervorhebung, die eindeutige Aktionszeile, die äußeren Klickflächen des Talblicks, zwei Bildreihen mit Blättern ab neun Funden, Übergabe an Knut, beide Rückgabewege des Hakens, private Antworten an Bilddetails, Inventar anderer Teilnehmer, Spielablauf, Editor und beide Wege zum Hafen. Die Öffentlichkeit der Gegenstände gilt für die eigene Welt. Das Prüfen der Sprechblasen und Pixel ersetzt keine Beurteilung von Humor, Lösbarkeit ohne Anleitung und räumlicher Plausibilität durch Spieler.

## Epic 40 und Tickets 41–61

Für die ergänzenden Entwürfe [62](.scratch/adventure-chat/issues/62-timed-actions.md) und [63](.scratch/adventure-chat/issues/63-frame-playback.md) sind dieselben öffentlichen Prüfwege vorgesehen. Die neuen Fälle stehen zur Abstimmung in den Tickets. [61](.scratch/adventure-chat/issues/61-sample.md) verbindet beide mit dem Fortsetzen und dem Abschluss in einer Gruppe.

Am 30.12.2026 hat der Benutzer die öffentlichen Testgrenzen der [Adventure-Planung](.scratch/adventure-chat/issues/40-adventure-epic.md) bestätigt. Die konkreten Fälle stehen in jedem Ticket. Die Bestätigung gilt für die Testplanung. Ausführung und Abnahme folgen je Paket.

| Grenze | Zu beobachtendes Verhalten |
| --- | --- |
| Browser und lokaler Editor | Vollständiger Soloweg, getrennte Ansichten, gemeinsame Bedienung, Vorschau ohne Wirkung auf das Spiel, Speichern und erneutes Öffnen |
| Echte Serverkommandos über SignalR | Trennung der Durchgänge, Wiedereintritt, unzulässige oder veraltete Eingaben und atomare Wirkungen bei gleichzeitiger Bedienung |
| Öffentliche Lade- und Speicherwege | Paketvalidierung, ungültige Verweise, unveränderte ältere Fixtures, Fortsetzen nach echtem Serverneustart und verständliche Ablehnung unpassender Spielstände |
| Öffentlicher Audiomixer und Browser | Weltwechsel, Szenenübergang, Überspringen und stummes Spiel ohne Einfluss auf den Fortschritt |

Lesbarkeit, räumliche Verständlichkeit, Rätsellogik, Timing und Klang bleiben Gegenstand manueller Spiel- und Hörproben. Zusätzliche Testgrenzen vor Einsatz abstimmen.

### Ticket 41 · Solodurchgang

- Browser und echte SignalR-Verbindungen prüfen zwei Durchgänge derselben Welt mit getrennten Teilnehmern, Chat, Bewegung, NPC-Reaktion und Inventar. Ein zweiter Tab mit kopierten Daten darf sich nicht an eine aktive Verbindung hängen. Neuladen und eine unterbrochene Verbindung müssen den eigenen Fund erhalten.
- Der Test mit kontrollierter Uhr prüft die Grenze von 30 Minuten ohne Wartezeit. Eine raumübergreifende Aktion darf den Start-Spawn des Solodurchgangs nicht blockieren. Bei Ablehnung bleiben Revision und Wiedereinstieg erhalten.
- Die Editorprüfungen decken zwei Welten, das neue Manifestfeld, eine fehlgeschlagene Speicherung, die isolierte Vorschau und den Neustart nach erfolgreichem Speichern ab. Ältere Manifeste lehnen das neue Feld ab.
