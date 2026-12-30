# 43 – Entdeckungen beim Untersuchen festhalten

**What to build:** Autoren können einem untersuchbaren Detail eine benannte Erkenntnis zuordnen. Wer ein Wappen betrachtet, erkennt es beim nächsten Besuch wieder.

**Blocked by:** Keine.

**Status:** done

## Acceptance criteria

- [x] Eine ausdrückliche Untersuchung liefert einen geänderten Folgetext. Vorbeilaufen, Mauszeiger und Vorschau lösen im Spiel nichts aus.
- [x] Wiederholen und gleichzeitiges Untersuchen liefern dieselbe Erkenntnis nur einmal. Die Gruppe kennt sie auch nach einem Raumwechsel. Unbekannte Ziele werden abgewiesen.
- [x] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Weltlader, Browser mit zwei Besuchern und SignalR einschließlich falschem Raum und Wiederholung.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 3.

## Umsetzung und Entscheidungen · 30.12.2026

Der Nutzer hat Ticket 43 direkt beauftragt. Sol hat den Autorenvertrag und die Ladeprüfungen umgesetzt, Terra die Eingabe, Vorschau und Editorprüfung. Die erste Zielart sind rechteckige Bilddetails. Nur **Schau an** oder der entsprechende Rechtsklick auf ein Detail mit `discovery` ruft den Server auf. Andere Antworten bleiben lokal. Ein Bedienpunkt ist wie bei bisherigen Bilddetails nicht erforderlich.

Die Erkenntnis-ID ist im Raum eindeutig. In anderen Räumen kann dieselbe ID mit einem eigenen Folgetext vorkommen. Der Server prüft Sitzung, Raum und Zuordnung unter der Sperre des Durchgangs. Nur das erste Einfügen der ID liefert den Ersttext. Das Wissen bleibt bis zum Ende oder Zurücksetzen des Durchgangs erhalten, unabhängig von Raum, Teilnehmer und Inventar. Keine dauerhafte Speicherung, Bedingungen oder Journalfunktion.

[Weltformat 1.19.0](../../../CONTENT-FORMAT.md#erkenntnisse-an-bilddetails-ab-1190) ist eine additive Minor-Version. Bisherige Daten behalten ihre Bedeutung, ältere Formate erlauben die neue Zuordnung erst nach bewusstem Upgrade. Die Referenzwelt 7.1.0 ergänzt die Pendeluhr um einen Folgetext und lässt die bisherigen Rätsellösungen unverändert. Keine neuen Abhängigkeiten.

## Prüfbelege · 30.12.2026

Am 30.12.2026 ausdrücklich abgenommen („Ticket 43 abgenommen.“). Lokaler Umsetzungscommit `6c80d3b`.

- Typprüfung, Clientbuild und 31 Node-Audiotests bestanden. Im ersten Release-Gesamtlauf scheiterten 22 Browserfälle an der fehlenden Tonzuordnung für 7.1.0. Nach Ergänzung der Versionsliste bestanden im erneuten vollständigen Release-Lauf alle 311 Server- und 210 Browser-/SignalR-Fälle ohne Warnungen.
- Weltlader und Editor prüfen ungültige Zuordnungen, Versionsgrenzen und den YAML-Rundlauf. Ältere Referenzfixtures und Schemabündel blieben unverändert. Drei automatisch erzeugte Bildänderungen an Belegen von Ticket 21 wurden nach den Läufen zurückgenommen.
- Zwei Browser zeigen getrennte Antworten bei gemeinsamem Wissen. SignalR prüft fehlende Teilnahme, falschen Raum, unbekannte ID, gleichzeitige Aufrufe, Wiederholung, zweiten Raum und unabhängigen Solostart. Die Editorprobe legt in einer zweiten Welt ein Detail auf dem Laufweg an und prüft Vorschau, Neustart und Spiel getrennt.
- Review von Autorendaten, Eingabe, privater Rückmeldung, Raumwechsel und Rücksetzen ohne offene technische Befunde. Lesbarkeit und Verständlichkeit bleiben der manuellen Abnahme vorbehalten.

## Manuelle Abnahme

1. [Spielkopie](http://127.0.0.1:54243/) in zwei Tabs mit verschiedenen Namen betreten. In der Lounge auf die Pendeluhr über dem Tisch zeigen und **Nimm** versuchen. Das verändert das Wissen noch nicht.
2. Im ersten Tab **Schau an** auf die Uhr anwenden. Nur dort erscheint „Das Pendel tickt im Takt der Wellen. Oder umgekehrt.“ Im zweiten Tab die Uhr rechts anklicken. Der Folgetext nennt den vierten Schlag. In den Garten und zurück gehen und erneut untersuchen. Der Folgetext bleibt.
3. Im [Editor der Spielkopie](http://127.0.0.1:54243/editor.html?worldId=reference) die Lounge auswählen. Unter **Bilddetails** die Pendeluhr mit der ID `wellentakt` prüfen. In der Vorschau **Schau an** wählen und die Uhr zweimal anklicken. Die Vorschau beginnt wieder mit dem Ersttext. Im Spiel bleibt der Folgetext.
4. Den Folgetext im Editor ändern, validieren, speichern und neu laden. Den gespeicherten Text prüfen und die Vorschau wiederholen. Speichern setzt den laufenden Fortschritt der Testwelt zurück. Die Kopie hat eigene Weltdateien.
