# 41b – Referenzwelt für die Türschwellenprüfungen einmal laden

**What to build:** Bei der Prüfung der Türschwellen zwischen Garten und Werkstatt sollen die fünf Koordinatenfälle dieselbe einmal geladene, unveränderte Raumgeometrie verwenden. Jeder Fehler soll weiterhin dem genauen Raum und Prüfpunkt zugeordnet werden können.

**Blocked by:** Keine fachlichen Blocker. Kleine Optimierung am Ende der geplanten Arbeiten. Kein Blocker für Ticket 42 oder den Abschluss von Epic 40.

**Status:** done

Am 30.12.2026 ausdrücklich abgenommen („Ticket 41 und 41b sind abgenommen.“). Umsetzungscommit `b2706e6`.

## Anlass

Im Serverlauf zu Ticket 41 lädt `WalkingSurface_MatchesTheDoorThreshold` in `ReferenceWorkshopTests` für jeden der fünf Punkte das vollständige Weltpaket. Die Laufzeit hängt dabei vor allem von der gemeinsamen Vorbereitung ab. Die Prüfung der fünf unterschiedlichen Punkte bleibt sinnvoll.

## Acceptance criteria

- [x] Die fünf Fälle verwenden pro gemeinsamem Testlauf eine einzige Vorbereitung der benötigten Referenzgeometrie. Andere Testklassen übernehmen keinen globalen veränderlichen Zustand.
- [x] Alle fünf Koordinaten und erwarteten Ergebnisse bleiben unverändert und einzeln auswählbar. Ein Fehler benennt weiterhin Raum, Punkt und Erwartung.
- [x] Ein isolierter Fall und die gesamte Testklasse bestehen unabhängig von der Reihenfolge. Die Prüfung des Hin- und Rückwegs bleibt erhalten.
- [x] Vorher und nachher mehrere vergleichbare Release-Läufe messen und die Beobachtung dokumentieren. Keine feste Zeitgrenze als Testbedingung.

## Testgrenzen

Die bestehende Prüfung über das geladene Weltpaket und die öffentliche Begehbarkeitsabfrage beibehalten. Die einmalige Vorbereitung im Diff prüfen. Keine Zähler im Produktcode, keine Änderung an Welt, Fixtures, Schema oder Laufzeit.

## Umsetzung und Prüfung · 30.12.2026

Auf ausdrücklichen Auftrag „ticket 41b umsetzen“ vorgezogen. NUnit lädt das Paket einmal pro Testklasse über `OneTimeSetUp`. Die fünf Koordinatenfälle und der Hin- und Rückweg lesen dieselben Raumdefinitionen von Garten und Werkstatt. Die Koordinaten und Erwartungen bleiben unverändert. Kein globaler Cache, keine Änderungen an Produktcode, Welt, Format, Fixtures oder Abhängigkeiten.

| Fünf Türschwellenfälle | Lauf 1 | Lauf 2 | Lauf 3 | Median |
| --- | ---: | ---: | ---: | ---: |
| Vorher | 3488 ms | 2814 ms | 2746 ms | 2814 ms |
| Nachher | 1743 ms | 1975 ms | 1722 ms | 1743 ms |

Jeweils drei separate Release-Läufe ohne Build. Gemessen wurde die Zeit vom Start bis zum Ende im TRX-Bericht einschließlich der einmaligen Vorbereitung. Die reine NUnit-Falldauer würde diese ausblenden. Der beobachtete Median sank um 1071 ms (38 %). Die Messung gilt nur für diese fünf Fälle und ist keine feste Zeitvorgabe.

## Abnahme wiederholen

1. Im Projektstamm `dotnet test tests/AdventureChat.ServerTests -c Release --filter "FullyQualifiedName~WalkingSurface_MatchesTheDoorThreshold&Name~118"` ausführen. Genau der Werkstattpunkt (49, 118) muss bestehen.
2. Mit dem Filter `FullyQualifiedName~ReferenceWorkshopTests` alle sechs Fälle prüfen. Für die Messung oben nur `FullyQualifiedName~WalkingSurface_MatchesTheDoorThreshold` mit `--no-build --logger trx` verwenden.

Geprüft wurden der einzelne Fall (1/1), die Klasse (6/6) und die Release-Serversuite (301/301). Diff auf unveränderte Prüfpunkte, einmalige Vorbereitung und fehlende Schreibzugriffe geprüft. Keine Browseränderungen.
