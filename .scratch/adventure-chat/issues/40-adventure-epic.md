# 40 – Epic: Eigenständige Adventures in Weltpaketen

**What to build:** Autoren gestalten ein vollständiges Adventure aus eigenen Inhalten. Spieler können es allein starten, unterbrechen, lösen und danach weiter erkunden. Gemeinsames Spielen bleibt freiwillig.

**Blocked by:** Keine für den Spezifikationsentwurf. Abschluss nach Abnahme der Pakete 41–63.

**Status:** draft

## Problem Statement

Die bestehende Welt teilt ihren flüchtigen Zustand zwischen allen Besuchern. Wer eine Geschichte von vorn erleben möchte, kann auf bereits gelöste Aufgaben treffen. Autoren können direkte Objektwirkungen und einfache Fragen formulieren, aber kaum ausdrücken, was jemand über mehrere Räume hinweg herausgefunden hat. Lesen, längere Gespräche und präzise Gerätebedienung brauchen eigene Darstellungen.

## Solution

Ein dafür eingerichtetes Paket bietet als ersten Weg ein eigenes Solospiel an. Besucher bestehender Chatwelten behalten das bisherige Verhalten. In neuen Adventures bleiben Funde und Entscheidungen im gewählten Durchgang. Hinweise sind freiwillig. Dieselben Regeln gelten auch, wenn mehrere Personen eine Partie teilen. Alle Beispiele sind durch Austausch der Inhalte auf eine andere Geschichte übertragbar.

## User Stories

1. Als Spieler möchte ich allein neu anfangen, damit niemand meine Rätsel vorab löst. ([41](41-solo.md))
2. Als Gastgeberin möchte ich Freunde gezielt in eine eigene Gruppe holen, damit andere Partien ungestört bleiben. ([42](42-groups.md))
3. Als Spieler möchte ich eine Beobachtung wiedererkennen, damit mein Wissen auch ohne Gegenstand erhalten bleibt. ([43](43-discoveries.md))
4. Als Autor möchte ich mehrere Wege zu einer Handlung zulassen, damit die Lösungsreihenfolge frei bleibt. ([44](44-conditions.md))
5. Als Spieler möchte ich lange Texte blättern und vergrößern, damit ich Hinweise im eigenen Tempo lesen kann. ([45](45-documents.md))
6. Als Spielerin möchte ich zwei Bilder vergleichen, damit ein erkennbarer Unterschied als Entdeckung zählt. ([46](46-image-details.md))
7. Als Spieler möchte ich nachfragen und zurückkehren, damit mir kein Thema durch die erste Auswahl verloren geht. ([47](47-dialogue.md))
8. Als Autorin möchte ich eine begründete Antwort wirksam machen, damit Gespräche Rätsel lösen können. ([48](48-dialogue-actions.md))
9. Als Spieler möchte ich ein Gerät aus der Nähe bedienen, damit kleine Bedienelemente ohne Präzisionsklicks erreichbar sind. ([49](49-devices.md))
10. Als Spielerin möchte ich vor der Bestätigung sehen, wie sich mehrere Einstellungen auswirken, damit ich gefahrlos experimentieren kann. ([50](50-controls.md))
11. Als Spieler möchte ich Belege und offene Fragen nachlesen, damit ich nach einer Unterbrechung wieder Anschluss finde. ([51](51-journal.md))
12. Als Spielerin möchte ich selbst über die nächste Hilfe entscheiden, damit andere weiter selbst rätseln können. ([52](52-hints.md))
13. Als Autor möchte ich die Folgen einer Entscheidung an mehreren Orten zeigen, damit die Welt sich nachvollziehbar verändert. ([53](53-phases.md))
14. Als Autorin möchte ich eine Handlung mit einer Bildfolge beantworten, damit ihre Wirkung sofort sichtbar wird. ([54](54-animation.md))
15. Als Spieler möchte ich Szenen in meinem Tempo ansehen, damit ich die Gruppe beim Lesen nicht aufhalte. ([55](55-scenes.md))
16. Als Autorin möchte ich eigene Klänge einem Paket zuordnen, damit es unabhängig von der Referenzwelt klingt. ([56](56-audio.md))
17. Als Spieler möchte ich passende Übergänge hören, damit nach einer Szene die richtige Atmosphäre zurückkehrt. ([57](57-scene-audio.md))
18. Als Spielerin möchte ich nach dem Ende weiter erkunden, damit ich die Folgen meiner Entscheidungen sehe. ([58](58-finish.md))
19. Als Spieler möchte ich nach einem Serverneustart fortsetzen, damit ich keine gelösten Aufgaben wiederholen muss. ([59](59-continue.md))
20. Als Spielerin möchte ich nach einer Pause die richtige Fassung der Geschichte vorfinden, damit meine Entscheidungen erhalten bleiben. ([60](60-resume-story.md))
21. Als Autor möchte ich ein vollständiges Beispiel ausprobieren, damit ich die Mechaniken in einer eigenen Geschichte einsetzen kann. ([61](61-sample.md))

22. Als Spieler möchte ich eine Einstellung vormerken, damit das Gerät selbst den passenden Zeitpunkt trifft. ([62](62-timed-actions.md))
23. Als Spielerin möchte ich eine Aufnahme bildweise prüfen und meine Beobachtung für die Gruppe sichern. ([63](63-frame-playback.md))

## Implementation Decisions

### Bestehende Leitplanken

- Ein Weltpaket enthält die veröffentlichte Definition. Ein **Spieldurchgang** bezeichnet einen konkreten, von anderen Durchgängen getrennten Fortschritt. Eine Teilnahme kann enden, während der Durchgang weiterbesteht. Ein **Spielstand** hält einen wiederherstellbaren Stand dieses Durchgangs fest.
- Eine **Erkenntnis** ist ein benannter Fund im Handlungsverlauf, der auch nach Abgabe eines Gegenstands bestehen kann. Eine **Phase** wählt die zur Handlung passende Fassung einer Spielumgebung. Die angeforderte Hilfestufe ist persönlich.
- Der Server entscheidet über gemeinsame Wirkungen. Eine Aktion prüft Voraussetzungen und übernimmt direkte Änderungen zusammen. Bestehende Bilddetails bleiben privat und wirkungslos, sofern keine neue Funktion ausdrücklich aktiviert wurde. Keine automatische Verkettung von Objektaktionen.
- Autorendaten bleiben deklarativ und versionsgebunden. Bestehende Schemabündel einschließlich Teilschemas bleiben unverändert. Jede Änderung begründet SemVer, benennt die ausdrücklich unterstützten Versionen und weist die bisherige Interpretation an unveränderten älteren Fixtures nach. Ohne Formatbezug genügt eine Begründung.
- Die Beispiele brauchen keine bestimmten Welt-IDs, Figuren, Rätselwerte, Audiodateien oder Verzeichnisse einer externen Geschichte. Weltpakete bringen eigene Inhalte mit. Die vorhandene Anwendung bleibt die gemeinsame Laufzeit.

### Vorschläge zur Klärung je Ticket

Die konkrete Datenform, Bedienung und Speicherstrategie sind offen. Bei neuen Funktionen für Autoren sollen Eingabe, verständliche Validierung, Speichern, erneutes Laden und isolierte Vorschau gemeinsam mit der Spielhandlung vorführbar werden. Im Spiel werden keine Autorenfunktionen aktiviert. Der Editor bleibt bei älteren Formaten ohne stilles Upgrade benutzbar. Ein neuer direkter Paketbedarf ist separat nach den Projektregeln zu prüfen.

## Testing Decisions

Am 30.12.2026 hat der Benutzer Aufteilung, Abhängigkeiten und öffentliche Testgrenzen für 41–61 bestätigt. Die Tickets benennen die konkreten Beobachtungen. Die Umsetzung jedes Pakets erfordert eine eigene Freigabe. Zusätzliche Testgrenzen sind vor deren Einsatz abzustimmen.

- Browser und lokaler Editor prüfen die sichtbare Handlung und die Trennung von Vorschau und Spiel. Zusätzlich beurteilt ein Mensch Lesbarkeit, Timing und Verständlichkeit.
- Echte Serverkommandos über SignalR prüfen die Wirkung konkurrierender oder abgewiesener Aktionen. Vorbilder sind die bestehenden Inventar-, Weltisolations- und Gesprächsprüfungen.
- Der öffentliche Lade- und Speicherweg prüft korrekte und absichtlich ungültige Pakete, Referenzen, Versionsgrenzen und Erhalt älterer Inhalte. Spielstände werden durch tatsächliches Fortsetzen geprüft.
- Für Audio dienen öffentlicher Mixer, Browser und Hörprobe. Keine Tests privater Felder oder zusätzlichen Testzugänge.

## Out of Scope

- Umsetzung oder Versionierung eines externen Adventures im Hauptprojekt, Übernahme seiner Texte, Medien oder konkreten Lösungen.
- Allgemeine Skript-VM, freie Ausdrücke, automatischer Ereignisbus und ausführbarer Autorencode.
- Inventar-zu-Inventar-Kombinationen, erzwungene Kooperation, Kontenpflicht, Hosting und dauerhafte Gruppenspeicherung in diesem Entwurf.
- Änderungen an Produktcode, veröffentlichten Formaten oder Installation von Abhängigkeiten im Rahmen der Planung.

## Further Notes

| Ticket | Vorführbares Ergebnis | Direkte Blocker |
| --- | --- | --- |
| [41](41-solo.md) | Eigenen Solodurchgang starten | keine |
| [42](42-groups.md) | Eine neue gemeinsame Partie beginnen | 41 |
| [43](43-discoveries.md) | Entdeckungen beim Untersuchen festhalten | keine |
| [44](44-conditions.md) | Aktionen mit mehreren Voraussetzungen ausführen | 43 |
| [45](45-documents.md) | Dokumente lesen und wieder öffnen | keine |
| [46](46-image-details.md) | Bildbereiche vergleichen und untersuchen | 45, 43 |
| [47](47-dialogue.md) | Mehrstufige Gespräche führen | keine |
| [48](48-dialogue-actions.md) | Mit einer Gesprächsentscheidung die Welt verändern | 44, 46, 47 |
| [49](49-devices.md) | Geräte in einer Nahansicht bedienen | 45 |
| [50](50-controls.md) | Schalter kombinieren und Anzeigen ablesen | 44, 49 |
| [51](51-journal.md) | Spuren und Belege im Journal nachlesen | 43, 45 |
| [52](52-hints.md) | Hilfen stufenweise und privat abrufen | 51 |
| [53](53-phases.md) | Räume mit dem Handlungsfortschritt verändern | 44 |
| [54](54-animation.md) | Objekte und Figuren mit Bildfolgen animieren | keine |
| [55](55-scenes.md) | Eine Szene am Einstieg und nach einem Fund ansehen | 43, 54 |
| [56](56-audio.md) | Eigene Musik und Geräusche im Weltpaket verwenden | keine |
| [57](57-scene-audio.md) | Ton mit Szenen und Phasen wechseln | 53, 55, 56 |
| [58](58-finish.md) | Ein Abenteuer beenden und die Welt weiter besuchen | 41, 44, 53, 55 |
| [59](59-continue.md) | Ein Solospiel speichern und fortsetzen | 41 |
| [60](60-resume-story.md) | Eine Geschichte nach einer Pause korrekt fortsetzen | 48, 52, 53, 58, 59, 62, 63 |
| [61](61-sample.md) | Ein kurzes eigenständiges Beispielabenteuer durchspielen | 42, 46, 48, 50, 57, 60, 62, 63 |
| [62](62-timed-actions.md) | Geräteaktionen für das nächste Zeitfenster vormerken | 50 |
| [63](63-frame-playback.md) | Aufnahmen abspielen und Einzelbilder untersuchen | 46, 49, 51 |

Zum Einstieg sind 41, 43, 45, 47, 54 und 56 unabhängig planbar. Empfehlung ist 41, weil der eigene Durchgang die wichtigste Erwartung beim Einstieg ist. Die Nummerierung gibt keine parallele Umsetzung vor. Das Beispielabenteuer dient als abschließende gemeinsame Probe, keine Einzelfunktion muss bis dahin auf eine Vorführung warten.

## Acceptance criteria

- [ ] Alle verlinkten Pakete sind einzeln fachlich abgenommen. Keine automatische Übernahme einer Abnahme auf das Epic.
- [ ] Ein vollständiger Weg inklusive aller freiwilligen Spuren ist allein möglich. Ein weiterer Durchgang beeinflusst ihn nicht.
- [ ] Ein unabhängiges Beispiel belegt den Wechsel der Inhalte ohne Änderung am Anwendungscode. Vorhandene Welten behalten ihr Verhalten.
- [ ] Editor, Spiel, Versionsgrenzen und Wiederaufnahme sind am gemeinsamen Beispiel nachgewiesen.
