# 59 – Ein Solospiel speichern und fortsetzen

**What to build:** Nach einer bestätigten Handlung lässt sich ein Solospiel auch nach geschlossenem Browser und neu gestartetem Server fortsetzen.

**Blocked by:** [41](41-solo.md).

**Status:** ready-for-human

## Acceptance criteria

- [x] Fortsetzen stellt Welt, Figur, Raum, gültige Position, Objektzustände und daraus abgeleitetes Inventar konsistent wieder her. Eine angefangene Bewegung muss nicht weiterlaufen.
- [x] Ein beschädigter, fremder oder unpassender Spielstand wird verständlich zurückgewiesen. Ein fehlgeschlagener Speichervorgang erhält den letzten gültigen Stand. Neues Spiel schützt vorhandenen Fortschritt vor versehentlichem Verlust.
- [x] Der Ablauf bleibt von der Editorvorschau getrennt. Bestehende Welten behalten ihr bisheriges Verhalten.

## Bestätigte Testgrenzen · 30.12.2026

Spiel über die öffentliche Bedienung schließen, Server neu starten und wieder aufnehmen. Negative Fälle für falsche Welt, Inhaltsversion und beschädigte Daten.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 19.

## Entscheidungen

Ein manueller Speicherplatz je Welt und Browserprofil. Der Server bestätigt die Daten und schützt sie mit ASP.NET Core Data Protection. Ein HttpOnly-Cookie bindet den Stand an das Browserprofil. Das Laden beginnt einen neuen, isolierten Solodurchgang. Neues Spiel und der flüchtige Wiedereinstieg im Tab ändern den Platz nicht. Überschreiben erfordert Bestätigung. Welt-ID, Inhaltsversion, Formatversion und Raumdefinitionen müssen zum gespeicherten Stand passen. Gruppen, gemeinsame Welt und Vorschau bleiben außen vor.

[Bedienung und technische Grenzen](../../../docs/solo-save.md) einschließlich Browserprofil, Schlüsselbund, 24-KiB-Grenze für die geschützte Nutzlast und möglichem Verlust des Zugriffs beim Löschen von Websitedaten. Ein Durchgang speichert nur bestätigte Zustände. Laufende Wege, Zwischenbilder, Posen, Gesprächsfenster, Chat und NPC-Bewegungen werden nicht fortgesetzt. Inventar wird aus den Objektzuständen abgeleitet. Bereits bekannte Erkenntnisse sind enthalten.

## Prüfbelege · 30.12.2026

Die Markierungen bezeichnen die technische Prüfung. Die menschliche Abnahme steht aus.

- Der Neustarttest scheiterte zunächst am fehlenden Speicherknopf. Nach Umsetzung schloss der Test Chromium mit eigenem persistentem Profil, beendete den ASP.NET-Host und startete beide erneut. Im zweiten Raum waren Bruno, sein Fußpunkt und der Bootshaken wieder da. Nach der Rückkehr zur Werkstatt war die Halterung weiterhin leer.
- Der erste erweiterte Lauf bestand sechs von sieben Fällen. Beim Test der fremden Welt ließ sich der Speicherknopf bereits während des Verbindungsaufbaus bedienen. Die Freigabe wartet jetzt auf den bestätigten Beitritt.
- Typprüfung und Clientbuild bestanden. Der anschließende gemeinsame gezielte Release-Lauf für 56 und 59 bestand mit 14 Serverfällen und 18 Browser-/SignalR-Fällen. Darunter waren alle acht neuen [SoloSaveTests](../../../tests/AdventureChat.E2ETests/SoloSaveTests.cs) und die bisherigen `SoloEntranceTests` und `SoloRunHubTests`. Geprüft wurden auch die Abweisung fremder Profile, falscher Welt, abweichender Inhalts- und Formatversion, geänderter Räume sowie beschädigter Daten. Ein simulierter voller Browserspeicher erhielt den bisherigen Stand. Auch Gruppen und die gemeinsame Welt dürfen über den Hub keinen Spielstand anlegen oder laden.
- Review der Bindung an die aktive Soloverbindung, der isolierten Wiederherstellung, der Schreibfehler und der Trennung vom Editor ohne offenen Befund. Die Vorschau verwendet ihre eigene Sitzung und bietet keinen Speicherweg für Solospiele. Diffprüfung sauber.
- Keine neuen Abhängigkeiten. Die Ablage gehört zum Spieldurchgang. Das Autorenformat, veröffentlichte Schemabündel und ältere Referenzfixtures bleiben durch Ticket 59 unverändert.

Typprüfung, Client-Build und vollständige Release-Suite für 56 und 59 bestanden. 396 Serverfälle und 246 Browser- und SignalR-Fälle, keine Auslassungen. Diffprüfung sauber.

## Manuelle Abnahme

1. [Knuts Hafencrew](http://127.0.0.1:54259/) in **Solo** öffnen. **Neues Spiel** und Bruno wählen. Mit **Nimm** den Bootshaken links an der Wand nehmen. An eine freie, gut erkennbare Stelle laufen und **Speichern** drücken. Die Erfolgsmeldung abwarten.
2. Den Browser schließen und den lokalen Server unter derselben Adresse mit demselben Port und Benutzerkonto neu starten. Im selben Browserprofil **Knuts Hafencrew**, **Solo** und **Spielstand laden** wählen. Bruno steht an der gespeicherten Stelle. Im Inventar liegt der Haken.
3. Über **Zur Weltwahl** ein **Neues Spiel** beginnen. Der Haken hängt wieder an der Wand. **Speichern** wählen und die Rückfrage abbrechen. Zur Weltwahl zurückkehren und den Spielstand laden. Der Haken liegt wieder im Inventar.
4. Mit **Gib** den Bootshaken an Knut übergeben. Erneut speichern und das Ersetzen bestätigen. Nach dem Laden bleibt der Haken abgegeben. In **Gemeinsam** und **Eigene Gruppe** ist kein Speicherknopf sichtbar.
