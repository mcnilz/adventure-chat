# 63 – Aufnahmen abspielen und Einzelbilder untersuchen

**What to build:** Ein Messgerät zeichnet eine wiederkehrende Folge auf. Spieler können die Aufnahme anhalten, vorwärts und rückwärts durchgehen, das Gesamtbild untersuchen und eine Beobachtung im Journal sichern.

**Blocked by:** [46](46-image-details.md), [49](49-devices.md), [51](51-journal.md).

**Status:** draft

## Acceptance criteria

- [ ] Ohne Medium, mit Schreibschutz oder bei fehlendem Signal erklärt das Gerät das Hindernis. Ein geschütztes Medium lässt sich nach Auswurf wiederverwenden. Ein fehlgeschlagener Versuch beschädigt keine Aufnahme.
- [ ] Bei gültigen Voraussetzungen genügt ein vollständiger Durchlauf. Die Aufnahme bleibt nach Schließen, Raumwechsel und erneutem Einlegen am Medium erhalten und steht der Gruppe zur Verfügung.
- [ ] Wiedergabe, Pause und Einzelbild vorwärts und rückwärts sind per Maus, Tastatur und Touch bedienbar. Jeder Schritt bewegt die Auswahl genau ein Bild. Am Rand bleibt sie beim ersten beziehungsweise letzten Bild. Der persönliche Abspielstand verändert keine fremde Ansicht.
- [ ] Nach dem ersten Schritt ist die ganze Folge abrufbar. Ein markierter, auch leerer Abschnitt lässt sich gezielt untersuchen. Erst die vorgesehene Untersuchung übernimmt die Übersicht einmal für alle als Beleg ins Journal. Die Lösung bleibt offen.
- [ ] Entfernt eine zweite Person das Medium, endet die laufende Bedienung nachvollziehbar. Veraltete Eingaben verändern weder ein neu eingelegtes Medium noch das Journal. Der gesicherte Beleg bleibt lesbar.
- [ ] Autoren können Bilder, Reihenfolge, Dauer, Beschriftungen, untersuchbare Bereiche und Beleg in einer zweiten Welt ändern, validieren, speichern, erneut öffnen und isoliert erproben. Leere Folgen, fehlende Bilder und ungültige Verweise werden abgelehnt.

## Vorgeschlagene Prüfungen

Im Browser eine Aufnahme von der Fehlbedienung bis zum Beleg durchspielen. Mit zwei Browsern unterschiedliche Positionen, Auswurf während der Betrachtung und denselben Fund prüfen. Über SignalR unzulässige Schritte und doppelte Bestätigung versuchen. Paket und Editor gemäß [Epic 40](40-adventure-epic.md), User Story 23, prüfen.

## Vor Umsetzung zu klären

Grenzen für Länge und Bildgröße sowie das Verhalten beim erneuten Öffnen festlegen. Die Bedienung soll mit vorgegebenen Bildfolgen auskommen. Eine Aufnahme realer Medien ist nicht erforderlich.
