# 41b – Referenzwelt für die Türschwellenprüfungen einmal laden

**What to build:** Bei der Prüfung der Türschwellen zwischen Garten und Werkstatt sollen die fünf Koordinatenfälle dieselbe einmal geladene, unveränderte Raumgeometrie verwenden. Jeder Fehler soll weiterhin dem genauen Raum und Prüfpunkt zugeordnet werden können.

**Blocked by:** Keine fachlichen Blocker. Kleine Optimierung am Ende der geplanten Arbeiten. Kein Blocker für Ticket 42 oder den Abschluss von Epic 40.

**Status:** draft

## Anlass

Im Serverlauf zu Ticket 41 lädt `WalkingSurface_MatchesTheDoorThreshold` in `ReferenceWorkshopTests` für jeden der fünf Punkte das vollständige Weltpaket. Die Laufzeit hängt dabei vor allem von der gemeinsamen Vorbereitung ab. Die Prüfung der fünf unterschiedlichen Punkte bleibt sinnvoll.

## Acceptance criteria

- [ ] Die fünf Fälle verwenden pro gemeinsamem Testlauf eine einzige Vorbereitung der benötigten Referenzgeometrie. Andere Testklassen übernehmen keinen globalen veränderlichen Zustand.
- [ ] Alle fünf Koordinaten und erwarteten Ergebnisse bleiben unverändert und einzeln auswählbar. Ein Fehler benennt weiterhin Raum, Punkt und Erwartung.
- [ ] Ein isolierter Fall und die gesamte Testklasse bestehen unabhängig von der Reihenfolge. Die Prüfung des Hin- und Rückwegs bleibt erhalten.
- [ ] Vorher und nachher mehrere vergleichbare Release-Läufe messen und die Beobachtung dokumentieren. Keine feste Zeitgrenze als Testbedingung.

## Vorgeschlagene Testgrenzen

Die bestehende Prüfung über das geladene Weltpaket und die öffentliche Begehbarkeitsabfrage beibehalten. Die einmalige Vorbereitung im Diff prüfen. Keine Zähler im Produktcode, keine Änderung an Welt, Fixtures, Schema oder Laufzeit.
