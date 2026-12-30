# ADR 0001 – Browserclient, .NET-Server und datenbasierte Räume
Datum: 28.10.2026.
Status: Produktrichtung bestätigt; konkrete technische Ausgestaltung vorgeschlagen.

## Kontext
Gewünscht ist ein begehbarer Chat mit Adventure-Anmutung im Browser und geringer npm-Abhängigkeitslast. Räume sollen einfach erstellt werden können.

## Entscheidung
TypeScript im Browser und .NET im Backend. Neue Implementierung statt SCUMM-Kompatibilität. YAML mit Schema für Autorendaten; PNG für Bilder. Raumeditor läuft ebenfalls im Browser und nutzt die Darstellung des Clients.
Canvas 2D, SignalR und serverseitiges Laden/Prüfen von YAML sind die technischen Startvorschläge. Einzelner Serverprozess, keine Datenbank im MVP.

## Folgen
Client und Editor teilen Koordinaten und Darstellung. Kein YAML-Parser im Browser nötig. Netzwerk-, Raum- und Inhaltsregeln bleiben in eigener Verantwortung. Build-/Testwerkzeuge können Node benötigen; der ausgelieferte Anwendungsserver benötigt es nicht.
Keine Vorbereitung eines allgemeinen Skript- oder Pluginsystems. Spätere Funktionen sollen auf stabilen IDs und getrennter Definition/Laufzeit aufbauen.

## Abgewogen
SCUMM-Kompatibilität bringt Aufwand für fremde Datenformate, ohne Multiplayer zu lösen. Desktopeditor benötigt eine weitere UI-Plattform. Vollständige Spieleengine wird erst bei nachgewiesenem Bedarf geprüft.

## Gruppenpartien, Ticket 42

Eine Gruppenpartie teilt sich die geladene Raumdefinition mit der Welt und verwaltet eigene Sitzungen, Inventar, NPCs und Raumchats. SignalR ordnet Nachrichten anhand der internen Durchgangs-ID und des Raums zu. Solodurchgänge bleiben auf eine aktive Verbindung mit eigenem Wiederaufnahmenachweis begrenzt.

Für Gruppen ohne Benutzerkonten genügt der Besitz des weltgebundenen Einladungscodes. Jedes Mitglied kann ihn weitergeben. Der Server erzeugt 16 zufällige Bytes und gibt den Code nur im Ergebnis eines erfolgreichen Gruppenbeitritts zurück. Der Client hält ihn für automatische Wiederverbindungen im Arbeitsspeicher. Er gelangt weder in die URL noch in den Raumzustand. Einzelne Mitgliedschaften lassen sich ohne Identitätsverwaltung nicht sperren.

Eine Gruppe bleibt auch nach dem Austritt der gründenden Person bestehen. Sind alle Verbindungen getrennt, bleiben 30 Minuten zum Wiederbeitritt. Ein Neustart oder das erfolgreiche Speichern der betreffenden Welt beendet ihre Durchgänge. Das Öffnen der Editorvorschau berührt sie nicht.

