# 47 – Mehrstufige Gespräche führen

**What to build:** Eine Figur spricht mehrere Zeilen im Wechsel mit dem Spieler. Antworten führen zu Unterthemen, Rückfragen und einem klaren Gesprächsende.

**Blocked by:** Keine.

**Status:** ready-for-human

Lokaler Commit `3d1ae73`. Die Abnahme wurde ausdrücklich auf später verschoben.

## Acceptance criteria

- [x] Ein Reisender kann nach einem Weg fragen, zum Ausgangsthema zurückkehren und ein weiteres Thema wählen. Auch längere Gespräche bleiben übersichtlich.
- [x] Zwei Besucher sprechen unabhängig. Verlassen, Abbruch und Wiederansprache blockieren keine Figur. Bisherige Frage-Antwort-Dialoge laufen unverändert.
- [x] Eine zweite Welt kann die Funktion mit eigenen Inhalten ohne Änderung am Anwendungscode nutzen. Autoren können das Beispiel im Editor prüfen, speichern, erneut öffnen und getrennt vom laufenden Spiel ausprobieren.

## Bestätigte Testgrenzen · 30.12.2026

Inhaltsprüfung auf unbekannte Ziele und ununterbrechbare automatische Schleifen. Zwei Browser prüfen Sprecherwechsel, Rücksprung und Abbruch.

Die gemeinsamen Regeln für Autorenformat, Kompatibilität, Editor und öffentliche Tests stehen in [Epic 40](40-adventure-epic.md). Die zugehörige User Story hat die Nummer 7.

## Entscheidungen

Direkter Auftrag ohne Rückfragen. Jede Ansprache beginnt im Thema `start`. Bis zu acht Optionen je Thema und 64 je Figur. Auf Frage und Antwort folgen bis zu acht weitere Zeilen. Erweiterte Dialoge blättert der Spieler selbst weiter. Nur eine ausdrückliche Auswahl wechselt das Thema. Rückfragen dürfen zum Einstieg zurückführen. `end` schließt nach der letzten Seite.

Sol hat Server, Schema und Inhaltsprüfungen umgesetzt. Terra hat den Gesprächseditor für vorhandene Figuren und den Editor-Browserfall ergänzt. Spiel und Vorschau verwenden die gleiche Darstellung. [Weltformat 1.23.0](../../../CONTENT-FORMAT.md#mehrstufige-gespräche-ab-1230) ist eine additive Minor-Version. Ohne die drei optionalen Felder bleibt die bisherige Bedienung erhalten. Die früheren Schemabündel und Referenzfixtures bleiben unverändert. Keine neuen Abhängigkeiten.

## Prüfbelege · 30.12.2026

Die Markierungen bezeichnen die technische Prüfung. Die menschliche Abnahme steht aus. Typprüfung, Clientbuild und vollständiger Release-Lauf bestanden mit 362 Serverfällen und 230 Browser- und SignalR-Fällen ohne Auslassungen. Review von Formatgrenzen, Themenbindung, Abbruch, Wiedereinstieg und Vorschau ohne offenen Befund. Drei vom Lauf überschriebene Bildbelege zu Ticket 21 wurden wiederhergestellt.

- Anfangs scheiterten Laden und Themenauswahl an einem unbekannten Feld und Fragen aus dem falschen Thema. Nach Umsetzung bestanden alle 17 gezielten Serverfälle. Sie prüfen unter anderem unbekannte Ziele, fehlenden Einstieg, unerreichbare Themen, ausgeschlossene automatische Übergänge, Mengen- und Textgrenzen sowie fremde und veraltete Auswahlen.
- Die beiden Spieltests mit [der Nachtfähre](../../../worlds/ferry/world.yaml) prüfen unterschiedliche Themen zweier Besucher bei derselben Figur, Sprecherfolgen, längere Antworten bei 640 × 360 Pixeln, Weiter per Knopf, Bild und Punkttaste, Rücksprung, reguläres Ende, Escape, Raumwechsel und Wiederansprache.
- Der Editorfall legte in einer Kopie der Referenzwelt bei Nela ein Thema an. Er prüfte ein fehlendes Ziel, Speichern, Neuladen und die Trennung von Entwurf und Spiel. Zunächst wurde die Formatwahl beim Laden der Lounge zurückgesetzt. Der Test wartet nun auf die geladene Raum-ID. Nachtest erfolgreich.
- Die neun Grafiken der eigenen Testwelt sind bytegleich mit den Vorlagen der Referenzwelt. Lokale Spielkopie und Editor erreichbar. Das Gespräch ändert keinen Weltzustand. Die Anlage neuer Figuren bleibt außerhalb des Gesprächseditors.

## Manuelle Abnahme

1. [Spiel](http://127.0.0.1:54247/) in zwei Fenstern betreten, etwa als Mara und Bruno. In beiden Fenstern **Rede** wählen und auf Knut links am Kai klicken.
2. Im ersten Fenster nach der Kartenstube fragen. Mit dem Textknopf, der Punkttaste oder Klicks ins Bild die Sprecherfolge lesen. **Was finde ich dort oben?** wählen. Die längere Antwort zur Uhr lässt sich in Ruhe lesen. Das zweite Fenster behält die Ausgangsfragen.
3. **Ich wollte noch etwas anderes fragen.** wählen. Nach der Nachtfähre und dann dem Preis fragen. Nach der letzten Zeile endet das Gespräch. Erneut ansprechen, eine Frage wählen und mit Escape abbrechen. Im anderen Fenster weiterreden.
4. Bei sichtbarer Fragenauswahl die Treppe links zur Kartenstube anklicken. Durch die Tür zurückkehren. Knut beginnt wieder mit der ersten Auswahl.
5. Im [Editor](http://127.0.0.1:54247/editor.html?worldId=ferry) den Fähranleger wählen. Unter **Gespräche** die Wegfrage und ihre Zusatzzeilen ansehen. Ein unbekanntes Ziel eintragen und prüfen. Wieder `stairs` eintragen, eine Zeile ändern, speichern und neu laden. Eine weitere Änderung ohne Speichern in der Vorschau mit **Rede** ausprobieren. Das normale Spiel zeigt nach erneutem Eintritt nur den gespeicherten Stand.
