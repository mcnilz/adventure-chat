# 44 – Aktionen mit mehreren Voraussetzungen ausführen

**What to build:** Eine Schleuse öffnet sich erst nach einer Entdeckung und den passenden Stellungen zweier Ventile in verschiedenen Räumen.

**Blocked by:** [43](43-discoveries.md).

**Status:** ready-for-human

Lokaler Commit `af7ea5e`. Die Abnahme wurde ausdrücklich auf später verschoben.

## Acceptance criteria

- [x] Alle nötigen Bedingungen und ausdrücklich alternative Wege werden unabhängig von der Lösungsreihenfolge geprüft. Bei Ablehnung erklärt der erste passende Hinweis das Hindernis.
- [x] Der Server prüft unmittelbar bei Ausführung. Änderungen, Verbrauch und gegebenenfalls neue Erkenntnisse erfolgen gemeinsam oder gar nicht. Keine Wirkung löst automatisch weitere Aktionen aus.
- [x] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Öffentlicher Weltlader für ungültige Verweise. Browser und SignalR für vertauschte Reihenfolge, Alternative, veraltete Eingabe und gleichzeitige Bedienung.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 4.

## Entscheidungen vom 30.12.2026

Nach ausdrücklicher Abnahme von Ticket 43 hat der Nutzer Ticket 44 beauftragt. Sol hat den Autorenvertrag und die Ladeprüfungen umgesetzt. Terra hat den Editor und seine Browserprüfung ergänzt.

Bis zu acht Gruppen müssen gemeinsam erfüllt sein. Je Gruppe genügt eine von bis zu acht positiven Alternativen. Die erste fehlende Gruppe liefert ihren Hinweis. Ein Fund im Bestand genügt für eine Bedingung, während `useItem` weiterhin die gezielte Benutzung verlangt. Eine direkte Wirkung kann den Fund verbrauchen. Eine erfolgreiche Aktion kann eine Erkenntnis vergeben. Verweise werden geprüft, die Lösbarkeit eines Rätsels wird nicht automatisch bewiesen.

[Weltformat 1.20.0](../../../CONTENT-FORMAT.md#voraussetzungen-für-objektaktionen-ab-1200) ist eine additive Minor-Version. Beide Felder sind optional. Frühere Aktionen, Schemabündel, Referenzwelt und ältere Fixtures bleiben unverändert. Keine neuen Abhängigkeiten. Die eigenständige [Mondschleuse](../../../worlds/tide/world.yaml) 1.0.0 verwendet elf unveränderte PNGs aus der Referenzwelt. Für diese neue Welt gibt es keine Tonzuordnung.

## Prüfbelege · 30.12.2026

Die Markierungen bezeichnen die technische Prüfung. Die menschliche Abnahme steht aus.

- Typprüfung und Clientbuild bestanden. 330 von 330 Release-Serverfällen inklusive 19 neuer Weltladerprüfungen bestanden. Schemavergleich und Prüfung der elf unveränderten Grafikdateien ohne Befund.
- Die ersten Browserfälle zeigten fehlende Aktionsfelder nach der Umwandlung der Bildpfade im Spiel. Die Übernahme beider Felder wurde in `IRoomService.cs` korrigiert. Beide Lösungswege der Mondschleuse, Priorität der Hinweise und das Speichern, Wiederöffnen und getrennte Ausprobieren in einer zweiten Welt sind nachgewiesen.
- SignalR prüft mit drei Verbindungen eine veraltete Eingabe und zwei gleichzeitige Bedienungen. Auch bei einer erst während der Geste geänderten Stellung im Nachbarraum bleiben Fund, Zielzustand und Erkenntnis bei Ablehnung unverändert. Bei Erfolg ändert eine direkte Wirkung den Stuhlzustand, ohne die zugehörige Aktion auszulösen.
- Im vollständigen Release-Lauf bestanden 214 von 215 Browser-/SignalR-Fällen. Die bereits bei Ticket 41 auffällige Gestenprobe im Editor sah nur eine Handposition. Im unveränderten Release-Nachtest zusammen mit allen fünf neuen Fällen bestanden 6 von 6. Kein zweiter Gesamtlauf. Die drei vom Testlauf erzeugten Änderungen an den Bildbelegen von Ticket 21 wurden zurückgenommen.
- Review von Formatgrenzen, Ausführungszeitpunkt, Verweisschutz, Vorschau und Spiel ohne offenen Befund für Ticket 44. Die zeitabhängige Gestenprobe bleibt zu beobachten.

## Manuelle Abnahme

1. [Spielkopie](http://127.0.0.1:54244/) öffnen. Im Schleusenhaus mit **Öffne** auf das Gitter klicken. Der erste Hinweis fragt nach Hochwasser. Die Gezeitenuhr über dem Kraken mit **Schau an** untersuchen und das Gitter erneut versuchen. Jetzt fehlt das Innenventil.
2. Den Hebel links vom Gitter mit **Öffne** bedienen. Das Gitter weist jetzt auf das Außenventil hin. Durch die linke Tür zum Kai gehen, den Hebel neben der Treppe öffnen und durch die Treppe zurückkehren. Die Schritte lassen sich auch auf zwei Teilnehmer verteilen.
3. Gitter öffnen, durch die Öffnung gehen und **Benutze** auf den Leuchtturm anwenden. Erst die beim Öffnen erworbene Erkenntnis und das aktuell offene Tor erlauben das Licht.
4. Im [Editor](http://127.0.0.1:54244/editor.html?worldId=tide) das Schleusenhaus und die Mondschleuse auswählen. Die Aktion **Öffnen** prüfen. In der Vorschau zuerst zum Kai gehen, das Außenventil öffnen und den Mond untersuchen. Ohne Blick auf die Uhr zurückkehren, Innenventil und Gitter öffnen. Die Vorschau verändert das laufende Spiel nicht.
5. Unter **Voraussetzungen** die zweite Gruppe nach oben schieben, prüfen, speichern und neu laden. In der frischen Vorschau sollte nun zuerst der Hinweis zum Innenventil erscheinen. Speichern setzt den Fortschritt dieser separaten Testwelt zurück.
