# Umsetzungsplan
Stand vom 30.12.2026. Maßgeblich für laufende Arbeiten ist der Status im jeweiligen Ticket. Die ursprüngliche Aufteilung und die Testgrenzen für 41–61 sind bestätigt. Die Ergänzungen und die neuen Tickets 62 und 63 sind Planungsentwürfe.

| Ticket | Vorführbares Ergebnis | Blocked by |
| --- | --- | --- |
| 01 | Lokal starten und eine Figur per Klick bewegen | keine |
| 02 | Mit servergeprüfter Wegfindung ein Hindernis umgehen | 01 |
| 03 | Zwei Browser sehen einander eintreten und laufen | 02 |
| 04 | Im selben Raum schreiben und Sprechblasen sehen | 03 |
| 05 | Zwischen zwei Räumen wechseln; Chat bleibt je Raum getrennt | 04 |
| 06 | Eigenen PNG-Raum im Editor erstellen, speichern und öffnen | 02 |
| 07 | Übergänge grafisch verbinden und die selbst erstellte Welt gemeinsam nutzen | 05, 06 |
| 08 | Multiplayer-Stabilisierung und Autorenbetrieb | 07 |
| 09 | Externe versionierte Weltpakete und Referenzwelt | 07, 08 |
| 10 | Weltwahl und isolierter Mehrweltbetrieb | 09 |
| 11 | Begehbare Karte und feste Figurengröße | 09; Gesamtabnahme: 10 |
| 12 | Horizontal scrollende Räume | 09; Gesamtabnahme: 10, 11 |
| 14 | Weltbezogene Figurenwahl mit passenden Sprites | 09, 10, 11 |
| 15 | Vordergrundobjekte mit Tiefenordnung im Spiel und Editor | 06, 09, 11; Zusammenspiel: 12, 14 |
| 16 | Neue Referenzwelt mit Mara/Bruno und Tischverdeckung | 14, 15 |
| 13 | Tiefenskalierung und drei Demo-Szenarien | 09, 11, 14, 15, 16; Gesamtabnahme: 12 (done) |
| 17 (done) | Verlässliche Bearbeitungen und Ungespeichert-Status im Raumeditor | 06, 07, 11–15 (done); menschlich abgenommen am 09.11.2026 |
| 18 (done) | Gesamte Spieloberfläche an Fensterbreite und -höhe anpassen; Vergrößern per Button | keine; menschlich abgenommen am 19.11.2026 |
| 19 (done) | Referenzrunde und Draufsicht gestalterisch an die Taverne angleichen | 13, 16 (done); menschlich abgenommen am 20.11.2026 |
| [20 (done)](.scratch/adventure-chat/issues/20-shared-object-actions.md) | Zwei Spieler ändern gemeinsame Objektzustände samt direkten atomaren Verknüpfungen | 09, 10, 15 (done); menschlich abgenommen am 12.11.2026 |
| [21 (done)](.scratch/adventure-chat/issues/21-state-dependent-navigation.md) | Tür-/Stuhlhindernisse und laufende Wege folgen sicher dem Zustand | 20 |
| [22 (done)](.scratch/adventure-chat/issues/22-verbs-and-interaction-editor.md) | Verben mit Objektsatz und vollständige Konfiguration im Browsereditor | 20, 21, 18; 06, 15, 17 (done) |
| [23 (done)](.scratch/adventure-chat/issues/23-interactive-reference-examples.md) | Tür, Stuhl und Schalter/Tor als erreichbare gemeinsame Referenzdemo | 20, 21, 22, 19 (done), menschlich abgenommen am 20.11.2026 |
| [24 (done)](.scratch/adventure-chat/issues/24-interactive-worlds-epic.md) | Epic für konfigurierbare Figureninteraktionen und NPCs | Planung frei, Umsetzung über 25–33 |
| [25 (done)](.scratch/adventure-chat/issues/25-object-state-transitions.md) | Sichtbare Übergänge zwischen konfigurierten Objektzuständen | 21, 22 (done), menschlich abgenommen am 20.11.2026 |
| [26 (done)](.scratch/adventure-chat/issues/26-character-animations-for-object-actions.md) | Gehaltene Posen und kurze Figurenanimationen je Objektaktion | 21, 22 (done), einschließlich direkter Verbenbedienung am 21.11.2026 abgenommen |
| [27 (done)](.scratch/adventure-chat/issues/27-npc-dialogue.md) | NPC mit „Spreche mit“ ansprechen und Antwort wählen | 22 |
| [28 (done)](.scratch/adventure-chat/issues/28-state-dependent-dialogue.md) | Gespräch verändert sich mit dem Objektzustand | 20, 27 |
| [29 (done)](.scratch/adventure-chat/issues/29-npc-movement.md) | NPC läuft eine zyklische Wegpunktfolge und pausiert für Gespräche | 21, 27 |
| [30 (done)](.scratch/adventure-chat/issues/30-follow-npc.md) | Einem NPC freiwillig durch mehrere Räume folgen und abbrechen | 27, 29 |
| [31 (done)](.scratch/adventure-chat/issues/31-combined-reference-scenario.md) | Objektinteraktionen, Dialog und Führung in einer Referenzszene erleben | 25, 26, 28, 30 |
| [32 (done)](.scratch/adventure-chat/issues/32-object-triggered-npc-reactions.md) | Optional eine Objektaktion mit einer gezielten NPC-Reaktion verbinden | 20, 21, 29 |
| [33 (done)](.scratch/adventure-chat/issues/33-speaking-animations-and-npc-art.md) | Spielerfiguren und NPCs sichtbar sprechen lassen, NPC-Gesten und eigene Referenzgrafik | 26, 27, 30 (done) |
| [34 (done)](.scratch/adventure-chat/issues/34-game-ui-polish.md) | Weltwahl mit Startraum, lesbare Spielleiste und Chat mit Tastaturbedienung und stabiler Leseposition | 14, 18, 27, 33 (done) |
| [35 (done)](.scratch/adventure-chat/issues/35-captains-treasure.md) | Kapitänstruhe und gemeinsames Bildinventar, neun Verben, Rechtsklick und Zielmarkierungen, maritime Werkstatt, Tilda und Joris, Standposen und getrennte Module für Eingabe und Navigation | 20–23, 25–33 (done) |
| [36 (done)](.scratch/adventure-chat/issues/36-gull-mail.md) | Nachtregatta mit Schlüsselbergung, Rückgabe des Hakens, Übergabe an Knut, Bilddetails, Randausgängen und Küstentreppe | 05, 20–23, 25–33 (done) |
| [37 (done)](.scratch/adventure-chat/issues/37-typescript-7-1.md) | TypeScript 7.1.2 für den Client | keine |
| [38 (done)](.scratch/adventure-chat/issues/38-reference-walkable-areas.md) | Erreichbare Gehflächen und Randausgänge | keine |
| [39 (done)](.scratch/adventure-chat/issues/39-chipcadence.md) | Adaptive Musik und Geräusche | keine |
| [40 (draft)](.scratch/adventure-chat/issues/40-adventure-epic.md) | Epic für eigenständige Adventures in Weltpaketen | Abschluss nach 41–63 |
| [41 (done)](.scratch/adventure-chat/issues/41-solo.md) | Eigenen Solodurchgang starten | keine |
| [42 (ready-for-human)](.scratch/adventure-chat/issues/42-groups.md) | Eine neue gemeinsame Partie beginnen | 41 |
| [43 (done)](.scratch/adventure-chat/issues/43-discoveries.md) | Entdeckungen beim Untersuchen festhalten | keine |
| [44 (ready-for-human)](.scratch/adventure-chat/issues/44-conditions.md) | Aktionen mit mehreren Voraussetzungen ausführen | 43 |
| [45 (ready-for-human)](.scratch/adventure-chat/issues/45-documents.md) | Dokumente lesen und wieder öffnen | keine |
| [46 (draft)](.scratch/adventure-chat/issues/46-image-details.md) | Bildbereiche vergleichen und untersuchen | 45, 43 |
| [47 (ready-for-human)](.scratch/adventure-chat/issues/47-dialogue.md) | Mehrstufige Gespräche führen | keine |
| [48 (draft)](.scratch/adventure-chat/issues/48-dialogue-actions.md) | Mit einer Gesprächsentscheidung die Welt verändern | 44, 46, 47 |
| [49 (draft)](.scratch/adventure-chat/issues/49-devices.md) | Geräte in einer Nahansicht bedienen | 45 |
| [50 (draft)](.scratch/adventure-chat/issues/50-controls.md) | Schalter kombinieren und Anzeigen ablesen | 44, 49 |
| [51 (draft)](.scratch/adventure-chat/issues/51-journal.md) | Spuren und Belege im Journal nachlesen | 43, 45 |
| [52 (draft)](.scratch/adventure-chat/issues/52-hints.md) | Hilfen stufenweise und privat abrufen | 51 |
| [53 (draft)](.scratch/adventure-chat/issues/53-phases.md) | Räume mit dem Handlungsfortschritt verändern | 44 |
| [54 (ready-for-human)](.scratch/adventure-chat/issues/54-animation.md) | Objekte und Figuren mit Bildfolgen animieren | keine |
| [55 (draft)](.scratch/adventure-chat/issues/55-scenes.md) | Eine Szene am Einstieg und nach einem Fund ansehen | 43, 54 |
| [56 (ready-for-human)](.scratch/adventure-chat/issues/56-audio.md) | Eigene Musik und Geräusche im Weltpaket verwenden | keine |
| [57 (draft)](.scratch/adventure-chat/issues/57-scene-audio.md) | Ton mit Szenen und Phasen wechseln | 53, 55, 56 |
| [58 (draft)](.scratch/adventure-chat/issues/58-finish.md) | Ein Abenteuer beenden und die Welt weiter besuchen | 41, 44, 53, 55 |
| [59 (ready-for-human)](.scratch/adventure-chat/issues/59-continue.md) | Ein Solospiel speichern und fortsetzen | 41 |
| [60 (draft)](.scratch/adventure-chat/issues/60-resume-story.md) | Eine Geschichte nach einer Pause korrekt fortsetzen | 48, 52, 53, 58, 59, 62, 63 |
| [61 (draft)](.scratch/adventure-chat/issues/61-sample.md) | Ein kurzes eigenständiges Beispielabenteuer durchspielen | 42, 46, 48, 50, 57, 60, 62, 63 |
| [62 (draft)](.scratch/adventure-chat/issues/62-timed-actions.md) | Geräteaktionen für das nächste Zeitfenster vormerken | 50 |
| [63 (draft)](.scratch/adventure-chat/issues/63-frame-playback.md) | Aufnahmen abspielen und Einzelbilder untersuchen | 46, 49, 51 |

Tickets 14–16 wurden am 04.11.2026 auf Benutzerauftrag als draft angelegt. Nur Planung beauftragt; andere Agenten übernehmen die spätere Umsetzung nach Bestätigung von Umfang und Testgrenzen. Verbindliche Reihenfolge laut anschließendem Benutzerauftrag: 14 → 15 → 16 → 13. Keine automatische Parallelbeauftragung. Formatversionen fortlaufend anhand des tatsächlichen Stands wählen; Ticket 13 ergänzt seine Demo-Anforderungen erst nach der neuen Referenzwelt.

Die Tickets liegen einzeln unter [.scratch/adventure-chat/issues](.scratch/adventure-chat/issues/).
Die Reihenfolge 01–07 ist die empfohlene serielle Umsetzung. Ticket 06 hängt fachlich nur von 02 ab; das ist keine automatische Beauftragung paralleler Agenten.

## Neue Planung 20–23 · 10.11.2026

Die vier Erweiterungspakete aus SPEC.md sind angelegt; Ticket 20 wurde separat umgesetzt und abgenommen, Ticket 21 danach separat einschließlich Sicherheitsregel umgesetzt und am 12.11.2026 mit „funktioniert“ abgenommen. Serielle Reihenfolge: **20 → 21 → 22 → 23**. Ticket 18 wurde am 19.11.2026 abgenommen. Ticket 22 wurde am 20.11.2026 einschließlich Nacharbeit abgenommen. Ticket 19 wurde am 20.11.2026 abgenommen. Ticket 23 wurde am 20.11.2026 einschließlich Nacharbeit abgenommen. Kein anderes Paket automatisch beginnen und keine parallele Umsetzung ableiten.

20 liefert nach Benutzerfeedback bereits eine erste klassische Verbenleiste mit Objektklick, Zustandsdarstellung und Mehrspielerkommandos; 21 ergänzt sichere Navigation; 22 vervollständigt das Autorenwerkzeug und die spätere Interaktionsintegration; 23 integriert erst danach Referenzinhalte. Datenverträge: 1.6.0 für Objektaktionen, 1.7.0 für mehrere Bedienpunkte und 1.8.0 für Ticket 21, ohne Änderungen eingefrorener Bündel. Die lokale Definition von Einschließen und die übrigen Paketentscheidungen für 21 wurden am 12.11.2026 vor Implementierungsbeginn ausdrücklich bestätigt; Details im Ticket.

## Beispiele in der Referenzwelt

Jede neue Spieler- oder Autorenfunktion erhält im selben Arbeitspaket ein konkretes Beispiel in der Referenzwelt. Funktionstickets formulieren die Fähigkeit und ihre Wiederverwendung unabhängig vom Motiv. Die Abnahmeschritte geben an, wo das Beispiel liegt, wie es vom regulären Start aus auf kurzem Weg erreicht wird und was dort beobachtbar ist.

Beispiele möglichst in vorhandene Räume und Stationen integrieren. Ein zusätzlicher Raum ist sinnvoll, wenn das Beispiel ihn benötigt, etwa für einen Raumübergang. Wo mehrere spezielle Räume einen gemeinsamen Zugang brauchen, kann ein zentraler Startraum mit klar erkennbaren direkten Wegen dienen. Platzierung und ein möglicher Hub werden beim jeweiligen Paket entschieden.

## Eigenständige Adventures · 30.12.2026

[Ticket 40](.scratch/adventure-chat/issues/40-adventure-epic.md) bündelt die User Stories, die gemeinsamen Abnahmekriterien und die direkten Abhängigkeiten. Die [Testgrenzen](TESTING.md#epic-40-und-tickets-4161) sind für die Planung bestätigt. Alle Funktionspakete schließen ihre Vorführung und die jeweils betroffenen Autorenfunktionen ein.

Die Tickets 42, 44, 45, 47, 54, 56 und 59 warten auf menschliche Abnahme. Die übrigen Pakete haben offene Blocker. Die Abnahme von 45 gibt 46, 49 und 51 frei. Die Abnahme von 44 gibt 53 frei, die von 54 gibt 55 frei. Der Abschluss des Epics erfordert die separate Abnahme aller Pakete einschließlich des unabhängigen Beispielabenteuers.

## Vorgezogene Testoptimierung

[41b – Referenzwelt für die Türschwellenprüfungen einmal laden](.scratch/adventure-chat/issues/41b-reference-threshold-tests.md) wurde am 30.12.2026 ausdrücklich abgenommen (done). Das separate Paket bleibt außerhalb der Abhängigkeiten von Epic 40. Alle fünf Koordinatenfälle bleiben einzeln erhalten.

## Meilensteine
M1 nach 02: Bewegung und Geometrie funktionieren an einem Beispiel.
M2 nach 05: Begehbarer Chat mit zwei handgeschriebenen Räumen.
M3 nach 07: dieselbe Erfahrung mit selbst im Editor erstellten Räumen.

## Statusmodell
draft → ready-for-agent → in-progress → ready-for-human → done.
blocked zusätzlich bei konkretem Hindernis mit Begründung. ready-for-agent erst nach Bestätigung von Paketumfang und Testgrenzen; done erst nach menschlicher Abnahme.
Ein technischer Review ersetzt keine Produktabnahme. Keine offenen Entscheidungen stillschweigend als beschlossen behandeln.
