# 61 – Ein kurzes eigenständiges Beispielabenteuer durchspielen

**What to build:** Ein kleines, mitgeliefertes Weltpaket führt die Fähigkeiten in einer neuen Geschichte zusammen. Eine Person kann alle Stationen ohne fremde Hilfe lösen.

**Blocked by:** [42](42-groups.md), [46](46-image-details.md), [48](48-dialogue-actions.md), [50](50-controls.md), [57](57-scene-audio.md), [60](60-resume-story.md), [62](62-timed-actions.md), [63](63-frame-playback.md).

**Status:** draft

## Acceptance criteria

- [ ] Eine Gruppe legt einen Bildbeleg nach Fehlversuch und Abbruch erneut vor. Nur die informierte Figur reagiert. Der Zugang öffnet einmal. Beleg und Aufenthaltsort abgelegter Dinge bleiben auch für später Beigetretene nachvollziehbar.
- [ ] Ein optionales Messgerät liefert einen Einzelbildbeleg. Der direkte Weg funktioniert ohne Aufnahme. Beim Fortsetzen nach Serverneustart bleiben Aufnahme und Beleg erhalten. Eine vor der Unterbrechung gespeicherte Vormerkung wirkt genau einmal.
- [ ] Im Gruppenlauf die Bestätigung konkurrierend auslösen und währenddessen in einem dritten Browser lesen. Phasenwechsel, Nachholen ab Szenenbeginn, lokales Überspringen, Register, Abspann und freies Weiterspielen zusammen prüfen.
- [ ] Beispielidee ist die Wiedereröffnung eines Wintergartens. Ein Mustervergleich, ein Gespräch und ein einstellbares Gerät ermöglichen zwei Ermittlungsreihenfolgen. Kein Inhalt aus externen Abenteuer-Repositories ist nötig.
- [ ] Solo lassen sich alle Spuren inklusive Hilfen, Speichern, Fortsetzen und Nachspiel erleben. Eine Gruppe kann sich aufteilen und später beitreten. Ein zweiter Durchgang bleibt unberührt.
- [ ] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Paket im Editor erneut öffnen, vollständiger Browserdurchgang allein und zu zweit, Serverneustart, stummer Durchgang und Vergleich mit unveränderten Bestandswelten.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 21.

## Vor Umsetzung zu klären

Kleinster Umfang und Platzierung des Beispielpakets. Dieses Ticket dient der zusammenhängenden Vorführung, jedes Vorgängerticket hat bereits eine eigene Abnahme.
