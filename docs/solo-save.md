# Ein Solospiel speichern und fortsetzen

Eine Welt mit der Auswahl **Solo** hat pro Browserprofil einen lokalen Speicherplatz. In der gemeinsamen Welt, in einer eigenen Gruppe und in der Editorvorschau gibt es diesen Platz nicht.

## Speichern

1. **Solo** wählen und die Welt betreten. Eine Aktion abschließen, etwa den Bootshaken in **Knuts Hafencrew** nehmen.
2. Über dem Spielfeld auf **Speichern** klicken. Ist der Platz schon belegt, fragt der Browser vor dem Ersetzen nach. Abbrechen behält den bisherigen Stand.
3. Die Meldung **Spiel gespeichert – in diesem Browser.** abwarten. Erst danach das Fenster schließen. Es gibt keine automatische Speicherung beim Verlassen.

Während einer Führung oder einer noch ausstehenden Objektgeste muss man die Aktion zuerst beenden. Im Gehen speichert der Server den bereits erreichten Fußpunkt. Die Figur steht nach dem Laden dort still.

## Fortsetzen

Im selben Browserprofil dieselbe Serveradresse mit demselben Port öffnen, die Welt und **Solo** wählen. Unter **Solospiel** gibt es bis zu drei Möglichkeiten.

| Auswahl | Wirkung |
|---|---|
| Spielstand laden mit Datum und Uhrzeit | Ein neuer unabhängiger Durchgang beginnt mit der gespeicherten Figur am gespeicherten Ort. Der Anzeigename kommt aus der aktuellen Auswahl. |
| Laufendes Spiel fortsetzen | Der Tab verwendet seinen flüchtigen Nachweis. Bis zu 30 Minuten nach Trennung ist ein Wiedereinstieg am Startpunkt möglich, solange der Server noch läuft. |
| Neues Spiel | Ein frischer Durchgang beginnt. Der gespeicherte Platz bleibt erhalten. Erst erneutes Speichern mit Bestätigung ersetzt ihn. |

Ein Inventargegenstand ist nach dem Laden genau dann verfügbar, wenn sein Objekt im passenden Zustand steht. Auch bereits erworbene Erkenntnisse bleiben erhalten. Chat, laufende Wege, Zwischenbilder, Posen, Gesprächsfenster und NPC-Bewegungen werden nicht fortgesetzt.

## Wenn das Laden oder Speichern scheitert

Die Weltwahl meldet eine unpassende Version, geänderte Räume und beschädigte oder fremde Daten. Bei einer Ladeablehnung bleibt der Platz unverändert. Wenn möglich, dieselbe Weltfassung und denselben Server wie beim Speichern verwenden. Ein gescheiterter Schreibversuch etwa bei vollem Browserspeicher lässt den vorherigen Eintrag erhalten.

Der Stand gehört zum lokalen Browserprofil. Wer es verwendet, kann auch die Spielstände dieses Profils laden. Beim Löschen der Websitedaten, beim Wechsel des Profils oder nach dem Schließen eines privaten Fensters kann der Zugriff verloren gehen. Ein Umzug der Daten in ein anderes Profil wird nicht unterstützt.

## Technische Entscheidungen

### Zuordnung und Schutz

Bei Installationen mit Solospielen stellt der Server bei der Verbindungsaufnahme ein zufälliges Profil-Cookie aus. Es gilt für den Hub-Pfad, ist `HttpOnly` und `SameSite=Strict`, bei HTTPS auch `Secure`. Die Laufzeit von 365 Tagen erneuert sich bei der Verbindungsaufnahme. Es gibt kein Benutzerkonto.

Nur die aktive Soloverbindung darf über `SaveSolo` einen Stand anfordern. ASP.NET Core Data Protection schützt den Serverinhalt für das Profil und das interne Speicherformat `AdventureChat.SoloSave.v1`. Für Neustarts müssen der Schlüsselbund und die Anwendungsidentität des Servers erhalten bleiben. Ein Server mit ausschließlich flüchtigen Schlüsseln eignet sich nicht für dauerhaftes Speichern.

### Ablage und Wiederherstellung

Der Browser ersetzt einen Eintrag `solo-save:<Welt-ID>` in `localStorage` mit einem einzigen Schreibvorgang. Uhrzeit und Figur dienen dort der Anzeige. Die maßgeblichen Werte stammen aus dem geschützten Serverstand. Die Größe des geschützten Textes ist auf 24 KiB begrenzt, damit beim Laden Platz für die übrige SignalR-Anfrage bleibt. Ein größerer Stand wird vor dem Schreiben abgewiesen.

Der Server prüft Profil, Welt-ID, Inhaltsversion, Formatversion und den SHA-256-Prüfwert der nach ID sortierten Raumdefinitionen. Dieser erkennt auch Editoränderungen ohne Versionswechsel. Der Server übernimmt die gespeicherten Objektzustände in einen frischen Durchgang. Erst wenn die Figur weiterhin spielbar und ihr Standort mit diesen Zuständen begehbar ist, gibt er den Durchgang frei. Gemeinsame Sitzungen und die Vorschau bleiben unberührt.

Das Speicherformat ist vom Autorenformat getrennt. Es gibt keine neuen YAML-Felder, geänderten Weltversionen oder Paketabhängigkeiten. Die Spielstände sind für die passende Weltfassung gedacht. Eine automatische Migration zwischen Versionen findet nicht statt.
