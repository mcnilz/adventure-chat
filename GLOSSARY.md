# Gemeinsame Begriffe
| Begriff | Bedeutung |
| --- | --- |
| World / Welt | Sammlung verbundener Raumdefinitionen |
| Room / Raum | Hintergrund, begehbare Flächen, Spawns und Ausgänge |
| Room definition / Raumdefinition | Gespeicherte, versionierte Autorendaten |
| Room state / Raumzustand | Flüchtige Teilnehmer und bestätigte Bewegungen |
| Actor / Figur | Sichtbare Repräsentation einer Teilnehmersitzung |
| Bildfolge | Zeitlich geordnete Zwischenbilder eines Objektübergangs. Optionale Figurenbilder folgen denselben Zeiten. Am Ende gilt das Bild des Zielzustands. |
| Raumklänge | Optionale Musik, Umgebungsgeräusche und Klänge bestätigter eigener Objektaktionen aus dem Weltpaket. |
| NPC | Computergesteuerte Figur in der Welt |
| Session / Sitzung | Serverseitig gebundene aktuelle Teilnahme |
| Spawn | Benannter gültiger Startpunkt in einem Raum |
| Exit / Ausgang | Erreichbarer Übergang zu Raum und Spawn |
| Walkable area / begehbare Fläche | Erlaubter Bereich für den Figurenfußpunkt |
| Footpoint / Fußpunkt | Positionsanker der Figur auf dem Boden |
| Route / Weg | Vom Server bestätigte begehbare Strecke |
| Snapshot | Vollständiger aktueller Zustand für Eintritt/Resynchronisierung |
| Room chat / Raumchat | Nachrichten ausschließlich für aktuelle Raumteilnehmer |
| Editor / Raumeditor | Lokales Browserwerkzeug für Raumdefinitionen |
| Ticket / Arbeitspaket | Abnehmbarer vertikaler Ausschnitt der Funktion |

## Geplante Welt- und Darstellungsbegriffe
| Begriff | Bedeutung |
| --- | --- |
| Weltpaket | Manifest, Räume und Ressourcen einer unabhängig bereitgestellten Welt |
| Welt-ID | Stabile Identität und Geltungsbereich einer Welt |
| Start-Spawn | Eintrittspunkt im Startraum einer Welt |
| Formatversion | SemVer-Version des öffentlichen Autorenvertrags und seiner Interpretation |
| Inhaltsversion | SemVer-Version einer konkreten Weltveröffentlichung |
| Schema-Bündel | Lokale, unveränderliche Schemas einer veröffentlichten Formatversion |
| Abwärtskompatibilität | Erhalt zugesicherter Bedeutung unterstützter älterer Welten auf neueren Servern |
| Legacy-Raumformat | Bestehendes Raumformat mit ganzzahligem `version: 1` |
| Draufsicht | Raumdarstellung mit von oben sichtbarer Figur |
| Figurengröße | Feste Rahmenhöhe in logischen Raumpixeln (16–128, Standard 64), Anker unten mittig am Fußpunkt |
| Bildschirmskalierung | Anpassung der Darstellung an den verfügbaren Bildschirm |
| Laufgeschwindigkeit | Serverbestimmte Bewegungsgeschwindigkeit, unabhängig von der optischen Größe |
| Kameraoffset | Lokale Verschiebung des sichtbaren Raumausschnitts |
| Tiefenfaktor | Positionsabhängiger Faktor für die Figurengröße mit festem Fußpunkt |

| Figurenkatalog | Optionales weltbezogenes Verzeichnis verfügbarer Figurengrafiken mit stabiler ID, Name, PNG und Quellraster |
| Defaultfigur | Explizit benannte Figur des Weltkatalogs für vorbelegte Auswahl und Editor-Vorschau |
| Quellraster | Framebreite und Framehöhe des PNG; unabhängig von der Zielhöhe im Raum |

| Raumobjekt | Grafisches PNG-Element mit stabiler ID, Position, Zielgröße und Tiefenlinie; unabhängig von Kollision |
| Tiefenlinie | Horizontale Raum-Y-Linie eines Objekts; Figuren dahinter werden von sichtbaren PNG-Pixeln verdeckt, bei gleicher Tiefe steht die Figur davor |

| Tiefenverlauf | Optionale hintere/vordere horizontale Bezugslinie mit je einem Faktor; linear interpoliert und außerhalb begrenzt |

## Interaktive Raumobjekte (20–23)

**Interaktives Raumobjekt:** Ein Raumobjekt mit benannten Zuständen und erlaubten Aktionen. Ohne solche Definition bleibt ein Raumobjekt rein grafisch.

**Objektzustand:** Der aktuelle benannte Zustand eines interaktiven Raumobjekts, beispielsweise eine offene Tür oder ein zurückgeschobener Stuhl.

**Anfangszustand:** Der vom Autor festgelegte Objektzustand beim Start einer Welt.

**Objektaktion:** Eine für einen Ausgangszustand ausdrücklich erlaubte Handlung mit festgelegten Zustandswirkungen, etwa Öffnen oder Ziehen.

**Direkte Objektverknüpfung:** Die ausdrückliche Zuordnung einer Objektaktion zu Zustandswirkungen an einem anderen Objekt derselben Welt. Sie löst keine weiteren Aktionen aus.

**Zustandsabhängiges Hindernis:** Eine ausdrücklich definierte gesperrte Bodenfläche, deren Lage oder Wirksamkeit vom Objektzustand abhängt.

**Sicherheitsanker:** Ein vor einer Zustandsänderung für eine Figur erreichbarer gültiger benannter Raumspawn oder nutzbarer Ausgang mit gültigem Zielspawn. Mindestens einer dieser bisherigen lokalen Anker muss nach der Änderung erreichbar bleiben; keine globale Lösbarkeitsgarantie.

**Verbenleiste:** Die sichtbare Auswahl von Handlungen, die mit einem Raumobjekt zu einem Aktionssatz kombiniert werden.

**Gemeinsames Inventar:** Menge der Gegenstände, die im aktuellen Durchgang für alle dortigen Teilnehmer verfügbar sind. Der ausgewählte Gegenstand gehört zur lokalen Bedienung.

**Inventargegenstand:** Ein durch seine weltweit eindeutige ID bezeichneter Fund mit Name, Beschreibung und Bild. Genau ein Objektzustand stellt ihn bereit. Verlässt das Objekt diesen Zustand, verschwindet der Gegenstand für alle.

**Übergabe** bezeichnet eine Aktion mit einem Fund am Gesprächspunkt einer feststehenden Figur. Sie wirkt auf das konfigurierte Objekt.

**Bilddetail** bezeichnet einen Bereich im Hintergrund mit privater Beschreibung und optionalen Antworten auf einzelne Verben. Nur mit ausdrücklich zugeordneter Erkenntnis verändert seine Untersuchung den Fortschritt.

## Begriffe für eigenständige Adventures (40–61)

**Spieldurchgang** bezeichnet den Fortschritt einer einzelnen Person oder Gruppe innerhalb einer Welt. Mehrere Durchgänge derselben Welt sind voneinander getrennt. Der Durchgang kann über eine einzelne Teilnahme hinaus bestehen.

**Gruppenpartie** ist ein eigener Spieldurchgang, dem weitere Personen mit einem Einladungscode beitreten können. Alle Mitglieder teilen Fortschritt und Inventar. Die öffentliche gemeinsame Partie der Welt bleibt davon getrennt.

**Erkenntnis** ist eine benannte Entdeckung im Durchgang. Alle Teilnehmer lernen sie durch Untersuchung eines zugeordneten Bilddetails oder durch eine erfolgreiche Objektaktion kennen. Sie bleibt unabhängig vom Inventar und vom aktuellen Raum erhalten.

**Voraussetzung** ist eine Gruppe von Möglichkeiten, von denen mindestens eine zutreffen muss. Eine Möglichkeit prüft einen Objektzustand, einen Fund im gemeinsamen Inventar oder eine Erkenntnis. Die erste unerfüllte Gruppe einer Aktion liefert den Hinweis.

**Dokument** bezeichnet die geordneten Text- und Bildseiten eines Bilddetails oder Inventargegenstands. Die aktuelle Seite und die Vergrößerung gehören zur privaten Ansicht.

**Gesprächsthema** ist die Gruppe von Fragen, die einer Person im aktuellen Gespräch zur Wahl stehen. Jede Ansprache beginnt bei `start`. Eine Antwort kann zu einem anderen Thema führen oder das Gespräch beenden.

### Geplante Erweiterungen

**Spielstand** ist der ausdrücklich gespeicherte Stand eines Solodurchgangs. Beim Laden entsteht ein neuer Durchgang mit der gespeicherten Figur, ihrem Standort und Fortschritt. Der flüchtige Wiedereinstieg im selben Tab bleibt unabhängig davon möglich.

**Phase** ist die vom Handlungsfortschritt abhängige Fassung der Spielumgebung.
