# 34 – Einstieg und Bedienung im Adventure Chat

**What to build:** Die Weltwahl gibt einen Vorgeschmack auf die gewählte Welt. Das Spiel hat eine zur Pixelgrafik passende, gut lesbare Bedienleiste. Der Raumchat lässt sich bequem per Tastatur bedienen und in Ruhe nachlesen.

**Blocked by:** Keine. Baut auf den abgenommenen Tickets 14, 18, 27 und 33 auf.

**Status:** done

Am 30.12.2026 bestätigte der Benutzer nach seinem Spieltest die Abnahme aller umgesetzten Tickets mit „Alles umgesetzte“.

Der Nutzer beauftragt am 18.12.2026 eigenständigen Feinschliff mit kleinen Sol- oder Terra-Agenten in höchstens zwei Stunden. Auswahl und Gestaltungsdetails liegen in diesem Auftrag beim umsetzenden Team. Epic 24 bleibt separat offen.

## Acceptance criteria

- [x] Die Weltwahl im Spiel ist zentriert, auch in kleinen Fenstern erreichbar und zeigt die ausgewählte Figur vor einer passenden Szene. Der Eintritt gelingt auch mit Enter im Namensfeld. Welten ohne Figurenkatalog und der Editor bleiben bedienbar.
- [x] Die Spieloberfläche zeigt den aktuellen Raum und unterscheidbare aktive, fokussierte und überfahrene Aktionen. Verben, Dialog, Führung und Chat bleiben bei proportionaler Skalierung erreichbar.
- [x] Enter aus dem Spielfeld fokussiert den Chat. Escape verlässt die Eingabe ohne Textverlust. Beim Lesen älterer Nachrichten verschiebt eine neue Nachricht den Verlauf nicht ungefragt. Über eine sichtbare Aktion gelangt man zurück zum Ende.
- [x] Browserprüfungen an öffentlicher DOM-/Canvasgrenze, Typcheck, Clientbuild, Gesamtsuite und Sichtprüfung. Spielgefühl und gestalterische Abnahme bleiben beim Nutzer.

Keine neuen Spielregeln, Serververträge, Abhängigkeiten, Grafiken oder Änderungen am Autorenformat. Die bestehende Referenzwelt zeigt alle Änderungen.

## Umsetzung und Grenzen

- Die Weltwahl nutzt die vorhandenen Endpunkte für Startraum und Figurenkatalog. Bei einem Weltwechsel werden ältere Antworten verworfen. In der Vorschau erscheint die gewählte Figur vor dem Raumhintergrund. Die Vorschau zeigt weder laufende Sitzungen noch den exakten Spawn. Bei einer fehlenden Vorschaugrafik bleibt der Eintritt möglich.
- Die Spielleiste zeigt den Raumnamen, die Verben und die Chat-Tasten. Eine gemeinsame Höhe für Verben, Gespräch und Führung hält das Spielfeld stabil. Bei sehr kleinen Fenstern schrumpft auch die Schrift weiter proportional. Die Weltwahl kann bei Bedarf scrollen.
- Enter aus dem Spielfeld wechselt zur Eingabe, Escape zurück. Fokussierte Schaltflächen behalten ihre Tastaturbedienung. Eigene Nachrichten verändern beim Nachlesen die Leseposition ebenfalls nicht. Bei einer neuen fremden Nachricht erscheint „Neue Nachrichten · Zum Ende“. Der Entwurf bleibt lokal in der laufenden Seite.
- Sol übernahm Weltwahl und Chat, Terra die erste Gestaltung der Spielleiste. Die beiden Sol-Agenten prüften anschließend jeweils den anderen Bereich. Im Review wurden die Draufsicht, die Position der Bildunterschrift, die Hervorhebung des aktiven Verbs und die Prüfung von Dialog und Führung bei 640 × 360 nachgebessert.
- Der Client liest bereits unterstützte Darstellungsdaten. Der Vertrag der Weltdateien und ihre Interpretation bleiben gleich. Format 1.16.0 und Referenzinhalt 5.8.0 bleiben unverändert. Kein SemVer-Schritt, keine Änderungen an Schemata, Fixtures, Bilddateien oder Lockfiles.

## Prüfung am 18.12.2026

- Lokaler Umsetzungscommit `a07fdfd`. Zur menschlichen Abnahme siehe Status.
- Locked Restore, TypeScript-Typcheck und Clientbuild bestanden. Sechs neue Browserfälle in `WorldEntranceTests`, `ChatReadingTests` und `ResponsiveLayoutTests` bestanden. Bestehende Prüfungen für Fenstergrößen und Raumwechsel um sichtbare Elemente ergänzt.
- Im ersten Durchlauf erwartete der neue Test für Welt B noch die Pixelfarbe von Welt A. Farbwert am zweiten Testbild überprüft und korrigiert. Die Prüfung skalierter Schaltflächen toleriert Rundung der sichtbaren Fläche auf 99,9 %. Der bestehende Rastertest sah einmal den blauen Platzhalter. Er wartet nun über `renderer.prepare` auf das tatsächliche Sprite statt zehn Millisekunden. Seine Pixelanforderungen bleiben unverändert.
- Abschließender vollständiger Release-Lauf von `dotnet test AdventureChat.slnx -c Release --no-restore` mit 268 Server- und 148 Browserfällen bestanden. Keine übersprungenen Tests. Lokale TRX-Berichte unter `tests/AdventureChat.ServerTests/TestResults` und `tests/AdventureChat.E2ETests/TestResults` mit Präfix `ui34-final`. Die drei im Lauf neu erzeugten Belege von Ticket 21 wurden auf ihren ursprünglichen Stand zurückgesetzt.
- Eigene Sichtprüfung von Figurenauswahl, kompakter Ansicht, Nelas Gespräch und zwei gleichzeitigen Chatfenstern einschließlich „Neue Nachrichten · Zum Ende“. Die Spielkopie läuft nur lokal im Spielmodus mit eigener Welt unter `.scratch/adventure-chat/evidence/34/preview` (Start-PID 33220). HTML, beide Stylesheets und die betroffenen JavaScript-Dateien wurden mit dem Clientbuild verglichen. Lokale Aufnahmen unter `.scratch/adventure-chat/evidence/34`. Diffprüfung und Review ohne offene technische Befunde.

## Manuelle Abnahme

1. [Spielkopie öffnen](http://127.0.0.1:53435/), zwischen Mara und Bruno wechseln und den Namen eintragen. Im Namensfeld Enter drücken. Oben sollte „Lounge“ stehen.
2. „Spreche mit“ wählen, Nela an der Bar anklicken und die Führung starten. Beim Einblenden der Fragen und beim Start der Führung soll das Spielfeld ruhig bleiben. Im Garten den Raumnamen prüfen und die Führung beenden.
3. Vom Spielfeld mit Enter in den Chat wechseln, etwas schreiben und Escape drücken. Erneut Enter drücken und den erhaltenen Entwurf senden. In einem zweiten Fenster denselben Raum betreten. Einige Nachrichten senden, im ersten Fenster nach oben scrollen und im zweiten weiterschreiben. Die Leseposition muss erhalten bleiben, bis „Zum Ende“ gewählt wird oder du selbst nach unten scrollst.
