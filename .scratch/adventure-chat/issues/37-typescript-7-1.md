# 37 – TypeScript 7.1.2

**What to build:** Den Client-Compiler von TypeScript 5.8.2 auf die stabile Version 7.1.2 aktualisieren und die genaue Version im npm-Lockfile festschreiben. ES2022 und die Strict-Einstellungen beibehalten.

**Blocked by:** Keine.

**Status:** done

Am 30.12.2026 bestätigte der Benutzer nach seinem Spieltest die Abnahme aller umgesetzten Tickets mit „Alles umgesetzte“.

Der Benutzer hat am 19.12.2026 Version, Paketumfang und Testgrenzen bestätigt. Geprüft werden der Restore aus dem npm-Lockfile, der Typcheck, der Clientbuild und bestehende Chromium-Tests für Spiel und Raumeditor.

## Acceptance criteria

- [x] `npm ci --ignore-scripts` installiert den festgeschriebenen Compiler. `tsc --version` meldet 7.1.2.
- [x] Typcheck und Clientbuild laufen mit der vorhandenen TypeScript-Konfiguration.
- [x] Bestehende Chromium-Tests prüfen die neu kompilierten Spiel- und Editormodule.

## Abhängigkeiten und Umfang

TypeScript bleibt die einzige direkte Entwicklungsabhängigkeit. Microsoft veröffentlicht und wartet das Apache-2.0-Paket. Die ebenfalls unter Apache-2.0 lizenzierten 21 optionalen Binärpakete sind im Lockfile vollständig auf 7.1.2 fixiert. npm installiert das zur Plattform und Architektur passende Paket. Die Binärpakete haben keine weiteren Abhängigkeiten. Der Compiler und seine Binärpakete haben keine Installationsskripte. Die ältere Compilerlinie wäre die Rückfalloption bei einer nachgewiesenen Inkompatibilität. [Microsoft-Release](https://github.com/microsoft/TypeScript/releases/tag/v7.1.2)

Die Änderung betrifft die Compilerinstallation. TypeScript-Quellen, Compileroptionen und Inhaltslogik kommen ohne Anpassung aus. Für das Autorenformat ergibt sich keine SemVer-Änderung.

## Prüfergebnisse

- `npm ci --ignore-scripts --no-audit`, Compiler-Versionsabfrage, `npm run typecheck` und `npm run build` waren erfolgreich. Der Diff enthält ausschließlich TypeScript-Änderungen im npm-Abhängigkeitsbaum. Alle 74 erzeugten JavaScript-Dateien sind bytegleich mit den Ausgaben von 5.8.2. In 30 zugehörigen Source Maps unterscheiden sich die Positionszuordnungen.
- Alle sechs Prüfungen aus `MapWorldTests` und `DynamicNavigationPreviewTests` bestanden. Sie decken Canvas-Darstellung, Bewegung, Chat, Raumwechsel, Speichern und Wiederladen von Editor-Anzeigeeinstellungen sowie Navigation und Objektaktionen in der Editorvorschau ab.
- Der zusätzliche Werkstatt-Editortest erreichte in zwei Läufen das Fünf-Sekunden-Limit beim Warten auf die sichtbare Speicherbestätigung. Der Server meldete für den Speichervorgang im zweiten Lauf HTTP 200. Die Ursache des Timeouts wurde nicht weiter untersucht. Die Vollsuite war nicht Teil des bestätigten Prüfumfangs.

## Nachtrag zum npm-Audit

Auf Benutzerauftrag ist das transitive `ws` im Lockfile von 7.5.13 auf 7.5.14 aktualisiert. SignalR erlaubt diese Patch-Version bereits. `ws` steht unter MIT und hat keine Installationsskripte. Die optionalen Peer-Abhängigkeiten sind weiterhin dieselben. 7.5.14 behebt CVE-2026-140009. [GitHub Advisory](https://github.com/advisories/GHSA-37g9-w4hg-h9qr)

`npm ci --ignore-scripts --no-audit`, Typcheck und Clientbuild bestanden erneut. `npm ls ws` bestätigt `@microsoft/signalr@9.0.6` → `ws@7.5.14`. Der vollständige `npm audit` einschließlich Entwicklungs-, optionaler und Peer-Abhängigkeiten meldete null Schwachstellen. Für den Lockfile-Nachtrag wurden keine Browserprüfungen wiederholt.

## Manuelle Abnahme

1. Den Client wie in der [README](../../../README.md#1-client-kompilieren) bauen und den Server starten. Im Spiel in die Referenzwelt eintreten, die Figur per Klick bewegen und eine Chatnachricht senden.
2. Den Server im Autorenmodus starten, `/editor.html?worldId=reference` öffnen und in der Raumvorschau eine Figur per Klick bewegen.
