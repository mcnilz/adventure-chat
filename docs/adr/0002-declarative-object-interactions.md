# ADR 0002 – Deklarative gemeinsame Objektaktionen ohne Ereignisketten

Datum: 10.11.2026. Status: fachliche Richtung zur Planung bestätigt; Datenfelder, Sicherheitsdefinition und Testgrenzen vor den einzelnen Implementierungspaketen bestätigen. Keine Implementierungsfreigabe.

Nachtrag 12.11.2026: Paket 20 einschließlich Datenvertrag, Bedienpunkt, Revisionen und Testgrenzen bestätigt; Umsetzung und tatsächlicher Prüfstand stehen in Ticket 20. Die Sicherheitsdefinition für Paket 21 bleibt separat zu bestätigen.

Weiterer Nachtrag: Auf Benutzerwunsch erhält 20 mehrere optionale Bedienpunkte in einem eigenen 1.7.0-Bündel; das veröffentlichte 1.6.0 bleibt unverändert. Das neue Navigationsformat für 21 verschiebt sich auf geplant 1.8.0.

Nachtrag 12.11.2026, Ticket 21: Benutzer bestätigt Fußpunkt einschließlich Sperrrand und Erhalt mindestens eines vorher erreichbaren lokalen Sicherheitsankers. Gesperrten vorgesehenen Spawn ablehnen, kein Ersatzspawn; ungültige laufende Wege neu berechnen oder am aktuellen Punkt stoppen und lokal melden, keine automatische Fortsetzung. Neues Format 1.8.0 mit absoluten Raumkoordinaten für explizite Zustandshindernisse und eigenen Ausgangssperren. Diese Bestätigung ersetzt die nachfolgenden historischen Planungsvorbehalte für Paket 21; 22/23 bleiben separat freizugeben. Vertrag und Toleranzen in CONTENT-FORMAT.md, tatsächliche Prüfung im Ticket.

## Entscheidung und Grund

Interaktive Raumobjekte erhalten endliche deklarierte Zustände und explizit erlaubte Aktionen. Eine Aktion setzt ihren eigenen und gegebenenfalls direkt benannte andere Objektzustände gemeinsam oder gar nicht. Zustandsänderungen lösen keine weiteren Aktionen aus. Dies ermöglicht reversible Tür-/Stuhlaktionen und Schalter-/Torverknüpfungen, ohne einen Skriptinterpreter, eine VM oder einen generischen Ereignisbus einzuführen. Die Grenze verhindert, dass ein scheinbar einfacher Schalter unbegrenzte automatische Ketten und deren Reihenfolge-/Abbruchprobleme in das Autorenformat einführt.

Der Server bestimmt den flüchtigen Zustand pro Weltinstanz und ordnet konkurrierende Aktionen eindeutig. Eintritt und Resynchronisierung erhalten den aktuellen Zustand, auch nach leerem Raum; Weltneustart lädt wieder die deklarierten Anfangszustände. Jeder Spieler kann erlaubte Gegenaktionen ausführen. Dauerhafte Speicherung und Besitz-/Undo-Historien sind hierfür nicht erforderlich und nicht beauftragt.

## Folgen und Grenzen

- Zustandsdarstellung, feste Positionen und Navigation bleiben ausdrücklich konfigurierte Angaben. Der Stuhl hat zwei Endpositionen, kein kontinuierliches Physikmodell. PNG-Alpha erzeugt keine Kollision. Gemeinsamer Renderer und gemeinsame autoritative Vorschau bleiben erhalten.
- Ein Zustandswechsel einschließlich direkter Verknüpfungen wird auf die resultierende Geometrie aller betroffenen Räume geprüft. Die bestätigte Richtung ist vollständige Ablehnung mit verständlicher Meldung bei Überdecken/Einschließen einer Figur. Die begrenzte Fußpunkt-/Sicherheitsankerregel in [Ticket 21](../../.scratch/adventure-chat/issues/21-state-dependent-navigation.md) ist noch ein Vorschlag; globale Erreichbarkeit der Welt und Lösbarkeit zukünftiger Aktionsfolgen werden nicht zugesichert. Keine zweite abweichende Browser-Wegfindung.
- Keine Inventargegenstände, kein Aufheben, Dialogsystem, frei formulierte Bedingungen oder automatische Aktionsketten. Klassische Verbenleiste und Objektsatz sind Bedienung für die erlaubten Aktionen, keine allgemeine Adventure-Engine.
- Formaterweiterungen sind optional: ältere grafische Objekte bleiben grafisch und alte Navigation bleibt unverändert. Auf Basis 1.5.0 ist für [20](../../.scratch/adventure-chat/issues/20-shared-object-actions.md) 1.6.0 geplant; die separat veröffentlichte Navigation aus 21 benötigt anschließend 1.7.0. Minor gilt nur bei erhaltenen Defaults und vollständiger alter Semantik. Kein bereits veröffentlichtes Schema/Teilschema wird ergänzt. Exakte Servermatrix und unveränderte ältere Fixtures weisen Unterstützung nach.

## Abgewogen

Skripte oder automatische Ereignisketten würden mehr Ausdruckskraft bieten, bringen aber Ausführungsgrenzen, Fehlerbehandlung und wesentlich komplexere Mehrspielerreihenfolge mit. Freie Möbelphysik erfordert kontinuierliche Kollisionsregeln statt zwei klarer Endzustände. Persistenz würde zusätzliche Lebenszyklus-/Migrationspflichten erzeugen; der ausdrücklich akzeptierte Reset beim Weltneustart vermeidet sie. Diese Optionen sind kein Teil des bestätigten Einstiegs.

Produktumfang und Auftrag stehen in [SPEC](../../SPEC.md), Reihenfolge und Status in [PLAN](../../PLAN.md); Einzelentscheidungen und Testgrenzen in Tickets 20–23. Es wird weder die Abnahme von 18/19 noch die Umsetzung der Erweiterung behauptet.

## Nachtrag zu Ticket 32

Eine erfolgreich abgeschlossene Objektaktion kann ausdrücklich einen NPC im selben Raum zu einem Ziel rufen. Der Server startet den Lauf nach der Zustandsübernahme mit der wirksamen Navigation. Ein abgewiesener oder unterbrochener Ruf hat keine Rückwirkung auf die Objektaktion. Der Ruf ändert keine Objektzustände und stellt keine Folgeaktionen in eine Warteschlange. Das optionale Feld folgt dem [Formatvertrag für 1.15.0](../../CONTENT-FORMAT.md#gezielte-npc-reaktionen-ab-1150).

## Nachtrag vom 22.12.2026 zu 35/36

Die bestätigte Erweiterung ersetzt den früheren Ausschluss von Inventar für Welten ab 1.17.0. Ein Objektzustand kann einen Gegenstand bereitstellen. Eine Aktion darf genau einen Gegenstand voraussetzen. Bei Verbrauch ändert eine direkte Wirkung den bereitstellenden Objektzustand. So werden Fund, Verbleib und Verbrauch über denselben Zustand geregelt, auch wenn zwei Spieler gleichzeitig handeln. Die Auswahl ist lokal, der Bestand gilt pro Weltinstanz und bleibt unabhängig von der Sitzung des Finders.

Diese Entscheidung vermeidet eine zweite Speicherung des Bestands und die Übergabe persönlicher Gegenstände bei Verbindungsabbruch. Sie setzt einen einzigen bereitstellenden Zustand pro Gegenstands-ID voraus. Mehrere identische Exemplare und Besitzrechte sind nicht abgebildet. Der Server prüft den Bestand vor Beginn und beim Abschluss verzögerter Aktionen. Alle Räume derselben Welt erhalten bei Bestandswechsel eine neue Revision. Die isolierte Vorschau leitet den Bestand aus ihren eigenen Objektzuständen ab. [Autorenvertrag](../../CONTENT-FORMAT.md#gemeinsames-inventar-ab-1170)

Mit `giveToNpc` erhält eine Gegenstandsaktion einen festen Empfänger im selben Raum. Die Übergabe folgt den Regeln der Aktion, ihre Reichweite bezieht sich auf den Gesprächspunkt. Das Zurücklegen eines Werkzeugs ist ein normaler Zustandswechsel. Für unbewegliche Hintergrunddetails ohne Wirkung genügen private Texte in `details`. So brauchen sie keine künstlichen Zustandswechsel.

## Nachtrag vom 30.12.2026 zu Ticket 43

Eine Erkenntnis kann sich auf mehrere Bilddetails in verschiedenen Räumen beziehen. Sie gehört deshalb zum Durchgang. Ab [Format 1.19.0](../../CONTENT-FORMAT.md#erkenntnisse-an-bilddetails-ab-1190) kann ein Detail mit `discovery` eine solche Zuordnung erhalten. Beim Untersuchen entscheidet der Server einmalig über die Aufnahme der ID. Die private Antwort richtet sich nach dem untersuchten Detail und dem bisherigen Wissen. So bleiben Inventar, Objektzustände und Raumrevisionen unabhängig von der Untersuchung. Einfache Bilddetails behalten ihre lokale Antwort.

## Nachtrag vom 30.12.2026 zu Ticket 44

Ab [Format 1.20.0](../../CONTENT-FORMAT.md#voraussetzungen-für-objektaktionen-ab-1200) geben Autoren bis zu acht erforderliche Gruppen mit je bis zu acht Alternativen an. Die zweistufige Form lässt sich mit festen Eingabefeldern bearbeiten. Jeder Gruppe ist genau ein Hinweis zugeordnet. Die erste unerfüllte Gruppe bestimmt die Rückmeldung, auch wenn mehrere Gründe zugleich vorliegen. Die Prüfung umfasst nur positive Aussagen über den Durchgang. Der Weltlader prüft Verweise, eine allgemeine Lösbarkeitsprüfung findet nicht statt.

Der Fund als Voraussetzung verlangt nur seinen Besitz im Durchgang. Die gezielte Benutzung bleibt über `useItem` geregelt. Zum Verbrauch ändert eine direkte Wirkung den bereitstellenden Objektzustand. Die optionale Erkenntnis wird erst bei erfolgreicher Anwendung vergeben. Jede Wirkung weist allein einen Wert zu und kann keine andere Aktion anstoßen.

## Nachtrag vom 30.12.2026 zu Ticket 45

Ab [Format 1.21.0](../../CONTENT-FORMAT.md#dokumente-ab-1210) trägt das Bilddetail oder der Fund die Seiten direkt. Der Server prüft beim Laden auch die Bildpfade später verfügbarer Funde. Ein eigener Katalog und zusätzliche Nachrichten für das Blättern entfallen. Die Sichtbarkeit folgt dem aktuellen Raum und dem gemeinsamen Inventar. Die Seiten sind Teil der ausgelieferten Weltdaten und eignen sich daher nicht für vertrauliche Inhalte.

Spiel und Editorvorschau verwenden denselben modalen HTML-Dialog. So können lange Texte bei kleinen Fenstern umbrechen, während sich das Spielfeld unabhängig davon skaliert. Das Untersuchen eines Bilddetails kann wie bisher eine konfigurierte Erkenntnis auslösen. Seitenwechsel und Zoom bleiben lokal und werden beim Schließen verworfen.

## Nachtrag vom 30.12.2026 zu Ticket 47

Das [Format 1.23.0](../../CONTENT-FORMAT.md#mehrstufige-gespräche-ab-1230) behält die Liste der Fragen je Figur. Ein Thema fasst Fragen zusammen. Die Menge der Themen ergibt sich aus den Fragen, sodass Autoren keine zweite Liste pflegen müssen. Ein Rücksprung verlangt eine neue Auswahl. Die Zeilen nach einer Antwort haben keine Sprungziele und ihre Anzahl ist begrenzt. Automatische Schleifen sind damit ausgeschlossen.

Der Server merkt sich das Thema für die jeweilige Verbindung und Ansprache. Er prüft die gewählte Frage mit der aktuell verfügbaren Antwort und den Zusatzzeilen. Die Vorschau rekonstruiert das Thema aus der gewählten Frage des Entwurfs. Beide Oberflächen nutzen dieselbe Darstellung. Erst spätere Tickets behandeln Weltwirkungen einer Gesprächsentscheidung.

## Nachtrag vom 30.12.2026 zu Ticket 54

Das [Format 1.24.0](../../CONTENT-FORMAT.md#bildfolgen-für-objektübergänge-ab-1240) ergänzt den vorhandenen Übergang um eine einmalige Bildfolge. Der Server bestätigt den Zielzustand sofort und überträgt Beginn, verstrichene Zeit und beim direkt bedienten Objekt die Sitzung der handelnden Figur. Das genügt auch bei späterem Beitritt. Spiel und Vorschau leiten aus derselben Zeit das Objektbild und die Spalte der optionalen Figurenreaktion ab. Einzelbilder brauchen keine eigenen Nachrichten.

Bei einer neuen Zustandsänderung endet die vorige Bildfolge sofort. Der Zielzustand liefert das dauerhafte Bild. Reine Positionsübergänge behalten ihre bisherige Sperre. Gehen und bestehende Posen der Figur haben Vorrang vor der kurzen Reaktion.
