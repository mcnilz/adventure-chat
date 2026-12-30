# 35 – Der Schatz des Kapitäns

**What to build:** Mit einem Fund aus der Spielwelt die Kapitänstruhe öffnen und die Pokalpflege für die Nachtregatta zweckentfremden. Das gemeinsame Inventar ist in eigenen Welten konfigurierbar. Ansehen, Zielmarkierungen, Werkstatt, Figuren und Standposen bleiben Bestandteil des Pakets.

**Blocked by:** Keine. Nutzt Objekte und NPCs aus den abgenommenen Tickets 20–23 und 25–33. Die UI von Ticket 34 ist lokal implementiert.

**Status:** done

Am 30.12.2026 bestätigte der Benutzer nach seinem Spieltest die Abnahme aller umgesetzten Tickets mit „Alles umgesetzte“.

## Nacharbeit vom 22.12.2026

Der Nutzer hat den gemeinsamen Nachtrag mit [36](36-gull-mail.md), SPEC-Erweiterung und Tests an Weltlader, SignalR, Browser und Editor einschließlich zweier Teilnehmer und Verbindungsabbruch bestätigt. Die erste Idee mit Hering und Möwe entfiel nach Sichtfeedback. Diese Kriterien ersetzen alle früheren Angaben zur Riegelfolge und zum Ausschluss von Inventar.

## Acceptance criteria

- [x] **Nimm**, privates Untersuchen und gezieltes Benutzen sind im gemeinsamen Inventar möglich. Wechsel und Verlassen des Raums verlieren keinen Fund. Ein zweiter Gast kann die Aufgabe übernehmen.
- [x] Eine falsche Kombination verändert nichts. Ein verbrauchter Fund verschwindet für alle. Auch bei einer verzögerten Geste zählt der aktuelle Zustand.
- [x] Die Kapitänstruhe braucht den passenden Schlüssel, lässt sich wieder öffnen und zeigt Pokal und Wachsdose. Die Werkstatttafel liefert einen Hinweis auf die Reparatur.
- [x] Weltformat, Upgrade, Editor und eigene Vorschau bilden das Beispiel ohne objektspezifische Regeln im Spiel ab. Ältere Schemata und Fixtures bleiben unverändert.
- [x] Rechts neben den neun Verben stehen zwei Reihen mit je vier reinen Bildplätzen ohne Überschrift. Beim neunten Fund erscheinen links die beiden Pfeile. Jeder Spieler blättert unabhängig. Chatkürzel sind nur noch über den Tooltip am Eingabefeld sichtbar.
- [x] Gehen ist die Standardaktion. **Gib** übergibt passende Funde an feststehende Figuren. Der Bootshaken lässt sich vor und nach der Bergung zurückbringen.
- [x] Die türkis unterstrichene Aktion ist per Rechtsklick verfügbar. Die Aktionszeile ergänzt einen ausgewählten Gegenstand beim Zeigen um sein Ziel, ohne den Befehl zu wiederholen.

## Umsetzung vom 22.12.2026

Ein aktiver Objektzustand kann einen Gegenstand bereitstellen. Eine Aktion mit `useItem` prüft serverseitig den aktuellen Bestand und setzt alle Zielzustände gemeinsam. Beim Bergen des Schlüssels landet der Haken sichtbar auf dem Steg. Die direkte Wirkung `key-ready` an der Truhe liefert dabei den Schlüssel. Der Haken kann am Steg wieder aufgenommen und in die Halterung zurückgebracht werden. Das hat keinen Einfluss auf den Schlüssel. Dieser bleibt nach dem Öffnen im Schloss. Beim Herausnehmen des Wachses wechselt das noch undichte Horn in den Zustand `wax-ready`. Dieser hält das Wachs verfügbar, unabhängig davon, ob jemand die Truhe schließt. Erst das Abdichten verbraucht es. Die detaillierte Anleitung zum Bauen eigener Rätsel steht im [Autorenformat](../../../CONTENT-FORMAT.md#gemeinsames-inventar-ab-1170).

Die neun Verben und die Gegenstandsfelder stehen erst mit Weltformat 1.17.0 zur Verfügung. Die optionalen Felder `inventoryItem`, `targetName`, `useItem`, `giveToNpc` und `details` rechtfertigen die Minor-Version. Veröffentlichte Schemata und ältere Fixtures sind unverändert. Die Referenzwelt erhält Inhalt 7.0.0, da Rätsel, Wege und bisherige Objektzustände ersetzt wurden. Es gibt keine neuen Abhängigkeiten. Die [gemeinsamen Prüfbelege](36-gull-mail.md#prüfung-vom-22122026) gelten für beide Tickets.

## Manuelle Abnahme

1. In der [Spielkopie](http://127.0.0.1:53828/) zwei verschiedene Figuren anmelden. Beim frischen Spiel sind rechts neben den Verben acht leere Plätze in zwei Reihen sichtbar. Ab neun Gegenständen in einer eigenen Welt die beiden Pfeile links testen. Mit der Maus über das Chatfeld fahren, **Enter** und **Esc** testen. Beim Verkleinern des Fensters bleiben alle neun Verben erreichbar.
2. In der Werkstatt den Bootshaken links neben der Tür nehmen. Der zweite Spieler kann ihn in einem anderen Raum mit der rechten Maustaste ansehen. Bei einem normalen Klick auf das Symbol und Zeigen auf den Korken nur eine Befehlszeile erwarten. Eine falsche Anwendung und **Esc** lassen den Bestand unverändert. Den Haken an der leeren Wandhalterung benutzen, wieder nehmen und die Seite des Finders schließen. Der andere Spieler kann weitermachen.
3. [Weg durch die Nachtregatta](36-gull-mail.md#manuelle-abnahme) ausprobieren. Die Truhe vor und nach dem Entnehmen des Wachses schließen und wieder öffnen. Es gibt nur eine Dose. Die Reparatur am Kai bewegt den Deckel nicht.
4. Im Autorenmodus einer separaten Kopie in der Werkstatt am Objekt `boat-hook` den Zustand `taken` wählen. Den Inventarnamen verändern und speichern. In der Vorschau den Haken nehmen, ansehen und am Kai ausprobieren. Der laufende Spielstand bleibt unabhängig.

## Nacharbeit vom 19.12.2026

Der Nutzer wünschte plausiblere Rätsel und Wege. Die Kapitänstruhe enthält den Wanderpokal der Nachtregatta aus [Ticket 36](36-gull-mail.md). Nela erklärt den Anlass und nach dem Öffnen die Herkunft der Goldenen Ente. Ida hat das Schloss gebaut und erklärt die Handbewegungen eines Ruderschlags. Die Skizze an der Tafel zeigt dazu die drei Pfeile. Die Truhe bleibt ein freiwilliges Rätsel und lässt sich auch nach einem Lauf öffnen.

Der lokale Commit `2a0ab4d` umfasst die gemeinsam überarbeiteten Tickets 35 und 36. Inhalt 6.0.0 verwendet weiterhin Weltformat 1.16.0. [Damals verwendete Spielkopie](http://127.0.0.1:53814/) und [gemeinsame Prüfbelege](36-gull-mail.md#prüfung-der-nachtregatta). Frühere Commit- und Versionsangaben unten dokumentieren den ursprünglichen Stand.

Der Nutzer wünscht am 18.12.2026 eine weitere eigenständige Runde Feinschliff am Spiel mit Sol oder Terra. Auswahl und Details dieses Pakets liegen beim umsetzenden Team. Der Nutzer hat die ursprüngliche Zeitgrenze für beide Runden auf 20 Uhr Ortszeit erweitert. Seine Ergänzungen betreffen die Werkstatt, weitere Figuren, die Haltung beim Anhalten und die Wartbarkeit der Anwendung.

## Historische Abnahmekriterien vom 19.12.

- [x] Auf Wunsch des Nutzers erhält die Werkstatt eine eigene maritime Kulisse und passende Requisiten. Sitzplatz, Tafel, Lift, Schalter und Übergänge bleiben bedienbar. Benutzen der Werkbank überträgt die Skizze auf die Tafel. Ansehen der beschrifteten Tafel verrät die Folge am Riegel.
- [x] Tilda und Joris erweitern die Auswahl der Spielerfiguren einschließlich Kartenansicht, Sprechen, Sitzen und Tafelgeste. Nela bleibt eine reine NPC-Figur.
- [x] Beim Anhalten stehen alle vier Spielerfiguren in jeder Blickrichtung mit den Füßen nebeneinander. Beim Loslaufen folgt sofort ein Schritt. Umlenken während des Gehens behält die Schrittfolge bei. Dies gilt auch für die Draufsicht.
- [x] Die Spielklasse koordiniert getrennte Module für Eingabe, Navigation und Interaktionen. Der Raumwechsel schließt alte Dialoge, bevor er den neuen Raum meldet. Vor einer Objektaktion wartet das Spiel nur auf die Grafik der eigenen Figur.
- [x] „Ansehen“ zeigt eine private Beobachtung zum aktuellen Zustand eines Objekts, zu einer Figur oder zu einem Ausgang. Die Aktion bewegt nichts, ändert keine Zustände und kehrt zu „Gehe zu“ zurück.
- [x] Gedrückthalten der Leertaste zeigt im Spiel interaktive Objekte, NPCs und Ausgänge an. Loslassen oder Fokusverlust beendet die Hilfe. Chat, Dialoge und Tastenbedienung bleiben ungestört.
- [x] In der Startlounge steht die Kapitänstruhe. Nela verweist auf Ida im Garten. Ida erklärt das Ruderschloss. Ziehen, Drücken, Ziehen und Öffnen macht eine goldene Ente mit Kapitänsmütze sichtbar. Falsches Ziehen oder Drücken setzt die Folge zurück und zeigt ein Kreuz am Riegel. Ein Blick oder ein verfrühter Öffnungsversuch verbraucht keinen Schritt. Schließen macht das Rätsel erneut spielbar. Nela hat nach der Lösung eine eigene Pointe.
- [x] Zwei Spieler können das Schloss abwechselnd bedienen und sehen denselben Fortschritt. Der Einstieg und die bisherige Führung bleiben zugänglich. Prüfungen über die öffentlichen Browser-, Canvas- und Inhaltsgrenzen, Typcheck, Clientbuild, Gesamtsuite, Diff- und Sichtprüfung.

Der vorhandene Weltvertrag genügt. Kein Inventar, keine neue Skriptsprache und kein besonderes Verhalten für fest codierte Raum- oder Objekt-IDs. Keine neuen Abhängigkeiten oder fremden Spielgrafiken.

## Umsetzung und Entscheidungen

- Die kurzen Rückmeldungen zu Gegenständen stammen aus dem angezeigten Zustand. Das Spiel zeigt den vorhandenen Anzeigenamen des aktuellen Zustands unverändert an. Derselbe Text erscheint im Editor bei der Zustandsauswahl. Es gibt keine Steuerzeichen oder Satzzeichenregeln für Autoren. Die Sprechphase ist lokal. Bei der nächsten Aktion verschwindet die Beobachtung, damit sie etwa die Kreidegeste freigibt. Eine Chatnachricht bleibt von dieser Behandlung ausgenommen.
- Die Leertaste gilt über dem Spielfeld und dem Dokumenthintergrund. Mausklicks auf Verben bringen den Fokus ins Spiel. Tastaturaktivierung belässt ihn am Knopf. Die Symbole folgen bewegten Zielen und der Kamera. Bei offenen Durchgängen mit Tür erscheint nur der Ausgangspfeil.
- Die Werkbank verwendet dieselbe Geste wie die Tafel und setzt deren Zustand über eine direkte Objektverknüpfung. Die Wege, Sperren, Sitzpositionen und Bedienpunkte in der Werkstatt bleiben erhalten. In der Lounge sperrt nur die kleine Bodenfläche der Truhe den Weg. Herkunft der Grafiken und Erzeugung der Pixelzeichnungen stehen in [ART-PROVENANCE.md](../../../worlds/reference/ART-PROVENANCE.md).
- In der bestehenden Viererserie sind die Spalten 0 und 2 die neutrale Haltung zwischen den Schritten. Die Schritte beginnen in Spalte 1 und wechseln mit Spalte 3. Beim Anhalten setzt die gemeinsame Bewegungssimulation Schritt und Zeitanteil zurück. Wegpunkte und neue Ziele im Lauf behalten die Phase. Das Raster der mitgelieferten und externen Figuren bleibt unverändert.
- `PlayerNavigation` übernimmt Zielanfragen und Ausgangsversuche. `PlayerInteractions` koordiniert Verben und den Abbruch von Objektaufträgen oder Gesprächen. `InputHandler` löst für Mauszeiger und Klick dieselben Ziele auf. `RoomState` ordnet das Aussehen der Spieler beim Eintritt und bei einem neuen Snapshot zu. Der Editor nutzt die gemeinsame Simulation und die Abläufe für Objekte und NPCs. [Architektur](../../../ARCHITECTURE.md)
- Referenzinhalt 5.9.0 als additive Minor-Version für zwei Spielerfiguren, Rätsel und zusätzliche Interaktion. Der Autorenvertrag 1.16.0 bleibt unverändert. Es werden nur vorhandene Anzeigenamen, Bilder, Zustände, Verben, Effekte und Dialogbedingungen verwendet. Keine neuen Pflichtfelder, Änderungen an veröffentlichten Schemas oder Anpassungen der älteren Referenzfixtures.

## Prüfbelege und Review

- Sol-Teilaufgaben für Truhe, Werkstattgrafiken, Figurenposen, Ansehen, Zielmarkierungen und Browserprüfungen. Die anschließende Sicht- und Integrationsprüfung zeigte einzelne Mundpixel außerhalb der Kontur und eine versetzte Kreidegeste. Nach der Korrektur liegen alle 912 Mundpixel innerhalb der acht Laufblätter. Die Tafel hängt über der Werkbank, die Pfeile stehen links außerhalb des üblichen Namensschilds. Das Kreidestück wird im Browser auf der Tafel geprüft.
- Die zweite Prüfung fand einen Sonderfall beim Eintreffen einer Führung. Die Markierung eines NPCs folgt nun der aktuellen Figur im Raum. Der wartende zweite Spieler sieht Nelas Symbol auch dann, wenn er vor ihr in der Werkstatt war.
- Manueller Browserdurchgang mit Tilda von der Auswahl über die Truhe und den Garten zur Werkstatt. Kreuz, Plan, Tafel und private Beobachtungen gesehen. Ein verzögertes Figurenbild zeigte kurz eine grüne Fläche. Der Renderer wartet nun mit dem Ersatzbild bis zu einem tatsächlichen Ladefehler. Ein eigener Test hält Nelas Bild an und gibt es anschließend frei.
- Die bisherigen Bildprüfungen erwarten jetzt vier spielbare Figuren und die aktuellen Farben von Hubplatte und Tafel. Die Editorprüfung kontrolliert die Antwort auf den Speichervorgang vor Erfolgsmeldung, Neuladen und Vorschau.
- Die Sichtprüfung mit Joris zeigt in allen vier Blickrichtungen eine ruhige Haltung nach der Bewegung. Geprüft wurden das Hin- und Zurücklaufen zwischen Bar und Truhe sowie das Anhalten an der Bar und vor dem Tisch. Die Browserprüfungen vergleichen zusätzlich 32 Kombinationen aus Figuren, Blickrichtungen und Perspektiven sowie den ersten Schritt, einen neuen Weg und den sofortigen Neustart.
- Beim Architekturreview mit Sol fielen unterschiedliche Ziele für „Spreche mit“, die Wartezeit auf fremde Gestenbilder und die Reihenfolge der Raumwechselmeldung auf. Die neuen Tests prüfen die Anzeige über Klingel und Ausgang sowie Maras Kreidegeste bei verzögertem Joris-Bild. Der Raumwechseltest reproduzierte auf dem vorherigen Stand das noch geöffnete Gespräch. Nach Umstellung der Reihenfolge bestanden dieser Fall und der bestehende Test für abgebrochene Annäherungen.
- [Lokale Spielkopie](http://127.0.0.1:53438/) unter `.scratch/adventure-chat/evidence/35/standing/` mit eigenem Weltordner, reinem Spielbetrieb und Bindung an die Loopback-Adresse. Beim Start am 18.12.2026 PID 36816. Der Figurenkatalog antwortete korrekt. Alle 176 ausgelieferten HTML-, CSS-, JavaScript-, YAML- und PNG-Dateien stimmen per SHA-256 mit dem geprüften Stand überein.

### Abschlussprüfung am 18.12.2026

- Lokaler Umsetzungscommit `79fe146`. Die Prüfung des vorgemerkten Diffs war ohne Befund. Keine Änderungen an Abhängigkeiten, älteren Testwelten, dem Design Guide oder veröffentlichten Schemas.
- Der erste Lauf mit den neuen Inhalten zeigte veraltete Erwartungen für die Figurenanzahl und für den Messingbeschlag der Hubplatte. Beide Tests verwenden jetzt die aktuellen Spielgrafiken. Die neue Bewegungsprüfung liest die fünf benannten Ergebnisse einzeln, damit Metadaten der Browserübertragung nicht als Wahrheitswert ausgewertet werden.
- Typcheck und Clientbuild bestanden. Der abschließende Lauf mit `dotnet test AdventureChat.slnx -c Release --no-restore` hat 268 Server- und 161 Browserfälle bestanden. Kein Fehler und kein übersprungener Fall. Die lokalen TRX-Berichte stehen unter `tests/AdventureChat.ServerTests/TestResults` und `tests/AdventureChat.E2ETests/TestResults` mit Präfix `crew35-verified`.
- Sieben aktuelle Aufnahmen unter `.scratch/adventure-chat/evidence/35/` zeigen die Stand- und Laufphasen, die Werkstatt und die Kapitänstruhe. Die drei automatisch neu geschriebenen Belege aus Ticket 21 sind wieder auf ihrem ursprünglichen Stand. Die ältere Zwischenkopie auf Port 53436 enthält noch die alten Standbilder. Für die Abnahme gilt Port 53438.

## Frühere manuelle Abnahme

1. Tilda und Joris in der Weltwahl vergleichen und mit je einer Figur in zwei Fenstern eintreten. Mit gedrückter Leertaste Nela, Klingel, Truhe und Gartenausgang finden. Den Hinweis loslassen und im Chat einen Satz mit Leerzeichen schreiben.
2. „Ansehen“ und die Truhe rechts vom Tisch anklicken. Die zweite Person sollte keine Bemerkung sehen. Nela nach der Truhe fragen und dann Ida im Garten ansprechen.
3. Rechts im Garten durch den Steinbogen in die Werkstatt gehen. Falls die Tür geschlossen ist, zuerst öffnen. Den Plan auf der Werkbank benutzen und die beschriftete Tafel ansehen. Den Stuhl herausziehen und benutzen. Die beiden Pfeiltasten an der Kraken-Uhr und den Torschalter ausprobieren.
4. In der Lounge die Truhe zweimal hintereinander mit „Ziehen“ bedienen. Nach dem Kreuz abwechselnd ziehen, drücken, ziehen und öffnen. In beiden Fenstern den Wanderpokal vergleichen. Nela nach der Goldenen Ente fragen und die Truhe schließen.
5. Vor dem Tisch nach rechts und links laufen, dann zur Bar und wieder zurück. Die Figur soll nach jedem Stopp beide Füße ruhig aufsetzen. Kurz vor dem Ziel auf die Gegenseite klicken und anschließend direkt wieder loslaufen.

Die Rätselzustände gelten wie alle Objektzustände für die laufende Welt. Ein Neustart setzt sie zurück. Bewegungseindruck, Stil, Humor und Schwierigkeitsgrad bleiben Teil der menschlichen Abnahme.
