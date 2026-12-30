# 42 – Eine neue gemeinsame Partie beginnen

**What to build:** Eine Gruppe beginnt eine eigene Partie und lässt gezielt weitere Personen mitspielen.

**Blocked by:** [41](41-solo.md).

**Status:** ready-for-human

Lokaler Commit `701e6ae`. Die Abnahme wurde ausdrücklich auf später verschoben.

## Acceptance criteria

- [x] Eine zweite Person tritt später bei und sieht das bereits verteilte Werkzeug. Ein anderer Durchgang derselben Welt bleibt unberührt.
- [x] Ein Gruppenmitglied kann eine neue Partie starten, ohne die bisherige Gruppe zurückzusetzen. Eine ungültige oder abgelaufene Einladung führt sicher zur Auswahl zurück.
- [x] Der Ablauf bleibt von der Editorvorschau getrennt. Bestehende Welten behalten ihr bisheriges Verhalten.

## Bestätigte Testgrenzen · 30.12.2026

Drei Browser, zwei Gruppen, gemeinsame Übergabe, Wiedereintritt und ungültiger Beitritt über den Server.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 2.

## Entscheidungen

Direkter Folgeauftrag ohne Rückfragen. Ab Weltformat 1.22.0 mit gesetztem `playMode` können Spieler zusätzlich eine eigene Gruppe starten oder einen Einladungscode einlösen. Jedes Mitglied kann den Code weitergeben. Wer geht, beendet nur die eigene Teilnahme. Die leere Gruppe verfällt nach 30 Minuten. Kein Benutzerkonto, kein dauerhafter Spielstand.

Sol hat Laufzeit, SignalR und Tests der Gruppenverwaltung umgesetzt, Terra Weltwahl, Einladung und Wiederverbindung im Spielclient. Das [neue Format](../../../CONTENT-FORMAT.md#gruppenpartien-ab-1220) ergänzt eine Wahl beim Einstieg und behält die bisherigen Voreinstellungen bei. Deshalb Minor-Version. Ältere Welt- und Raumschemata, Teilschemata und Fixtures unverändert. Keine neuen Abhängigkeiten.

## Prüfbelege · 30.12.2026

Die Markierungen bezeichnen die technische Prüfung. Die menschliche Abnahme steht aus. Typprüfung, Clientbuild und vollständiger Release-Lauf bestanden mit 345 Serverfällen und 227 Browser- und SignalR-Fällen. Keine Auslassungen. Die kontrollierte Uhr belegt den Ablauf erst nach dem letzten Austritt. Formatgrenzen, weltbezogener Reset und Trennung der Einladungen im Review ohne offenen Befund. Drei vom Lauf überschriebene Bildbelege zu Ticket 21 wurden wiederhergestellt.

- Der erste Hubtest erhielt vor der Umsetzung die Ablehnung der unbekannten Spielart. Nach der Umsetzung waren Gruppenbeitritt und Chat mit fünf SignalR-Verbindungen erfolgreich. Der Code ist nur im Beitrittsergebnis der Mitglieder enthalten.
- Die erste Fassung der Beispielwelt hatte eine unvollständige Dialogauswahl, ein ungeschütztes Komma im YAML und einen zu weit entfernten Gesprächspunkt. Nach der Korrektur bestanden drei gezielte Browserfälle. Drei Browserkontexte prüften Werkzeug, spätere Teilnahme, Übergabe an Knut, unabhängige Gruppe und Wiedereintritt. Weitere Fälle prüften die Rückkehr nach falschem Code, echten Verbindungsabbruch und das Upgrade von 1.21.0 mit Speichern, Neuladen und isolierter Vorschau.
- Die [Beispielwelt](../../../worlds/crew/world.yaml) enthält sieben bytegleich übernommene Bilder der Referenzwelt. Einstieg, Einladen-Schaltfläche und Bootswerkstatt in der lokalen Spielkopie visuell geprüft.

## Manuelle Abnahme

1. [Knuts Hafencrew](http://127.0.0.1:54242/) in drei Fenstern öffnen. Im ersten **Eigene Gruppe** und **Neue Gruppe gründen** wählen, eintreten und unter **Einladen** den Code kopieren. Mit **Nimm** den Bootshaken ganz links an der Wand holen.
2. Im zweiten Fenster **Eigene Gruppe** und **Mit Code beitreten** wählen. Den Code einfügen. Der Haken liegt im Inventar. Im dritten Fenster eine neue Gruppe gründen. Dort hängt der Haken weiterhin an der Wand.
3. Im zweiten Fenster **Gib**, den Haken und Knut rechts anklicken. Der Haken verschwindet in den ersten beiden Fenstern. Knut bestätigt die Übergabe im Gespräch. Im dritten Fenster bleiben Haken und Chat unabhängig.
4. Im zweiten Fenster über **Zur Weltwahl** eine neue Gruppe gründen. Der Haken ist wieder da. Zur alten Gruppe mit dem ursprünglichen Code zurückkehren. Knut hat den Haken weiterhin. Einen veränderten Code probieren. Eine Meldung führt zur Auswahl zurück.
5. Im [Editor](http://127.0.0.1:54242/editor.html?worldId=crew) die Vorschau starten und den Haken nehmen. Die Gruppe bleibt unverändert. Erst Speichern beendet die Durchgänge dieser Testwelt. Nach 30 Minuten ohne Mitglieder oder einem Serverneustart verfällt der Code ebenfalls.
