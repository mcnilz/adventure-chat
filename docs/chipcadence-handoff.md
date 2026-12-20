# Handoff für ChipCadence · Kurze, wiederkehrende Soundeffekte

**Erledigt mit ChipCadence 0.3.0.** Adventure Chat verwendet die vorgeschlagene Option im Spiel und in der Hörprobe. Der getrennte Wiedergabeweg wurde entfernt. Die folgende Reproduktion dokumentiert den Ausgangspunkt und das weiterhin gültige Standardverhalten ohne Option. Die aktuelle Integration steht in der [Audioanleitung](audio.md).

20.12.2026 · Adventure Chat, Ticket 39 · Geprüft mit `chipcadence@0.2.0`, Songformat 1.1.0, 48 kHz

## Gewünschte Änderung

Bitte ermöglicht bei `playSfx` einen **kurzen, explizit begrenzten Ausklang pro Aufruf** im öffentlichen Mixer und im Browserplayer. Die aktuelle Version dokumentiert zwei Sekunden Ausklang für jede endliche Session. Bei kurzen, häufig wiederholten Geräuschen bindet das alle vier Effektplätze, obwohl die Klänge längst verklungen sind.

Unsere Figur bekommt alle 480 ms einen Schritt. In der Nähe der Pendeluhr kommt einmal pro Sekunde ein Tick oder Tock dazu. Gleichzeitig sollen Aktionen wie die Klingel hörbar bleiben. Die acht Schrittvarianten dauern musikalisch höchstens 143 ms, die Pendelgeräusche rund 71 ms. Sie brauchen kein langes Echo.

## Reproduktion mit der öffentlichen API

Den folgenden Code als `repro.mjs` in einem Node-Projekt mit ChipCadence 0.2.0 speichern und mit `node repro.mjs` ausführen. In Adventure Chat eignet sich nach dem regulären Restore das Verzeichnis `src/AdventureChat.Client`. Die Probe enthält ihr Instrument und benötigt weder Browser noch Spielserver.

```js
import { createAudioMixer, loadSong, renderSong } from 'chipcadence';

const loaded = await loadSong(`
version: "1.1.0"
kind: song
title: short-step
bpm: 210
rowsPerBeat: 12
instruments:
  shoe:
    version: "1.1.0"
    kind: instrument
    name: shoe
    oscillators:
      - wave: sine
        gain: 0.5
    ampEnvelope:
      attack: 0.002
      decay: 0.03
      sustain: 0.05
      release: 0.02
tracks:
  foot:
    instrument: shoe
patterns:
  step:
    rows: 5
    tracks:
      foot:
        - "0 F3 2 0.72"
sequence:
  - step
`);
if (!loaded.ok) throw Error(JSON.stringify(loaded.diagnostics));
const rate = 48000;
const mixer = createAudioMixer({ sampleRate: rate });
const render = ms => mixer.render(new Float32Array(ms * 48), new Float32Array(ms * 48));
const pcm = renderSong(loaded.value, { sampleRate: rate });
console.log('musicalFrames', pcm.musicalFrames);
for (let i = 0; i < 5; i++) {
  console.log(i * 480, 'ms, activeSfx before', mixer.state.activeSfx);
  try {
    mixer.playSfx(loaded.value);
  } catch (error) {
    console.log(error.toString());
    break;
  }
  render(480);
}
render(200);
console.log('2120 ms, activeSfx', mixer.state.activeSfx);
mixer.dispose();
```

Der lokale Lauf mit 0.2.0 ergab folgende Ausgabe.

```text
musicalFrames 5714
0 ms, activeSfx before 0
480 ms, activeSfx before 1
960 ms, activeSfx before 2
1440 ms, activeSfx before 3
1920 ms, activeSfx before 4
RangeError: Four sound effects are already playing.
2120 ms, activeSfx 3
```

Der erste Effekt hält den Platz für 5.714 musikalische Frames plus 96.000 Ausklangframes, insgesamt rund 2,119 Sekunden. Der fünfte Aufruf scheitert bereits nach 1,920 Sekunden. Der Fehler oben stammt vom synchronen Mixer. Der Browserplayer sendet Befehle an das Worklet und erhält seinen Zustand asynchron. Ein Client kann die Belegung daher nur näherungsweise mit `activeSfx` vorhersagen.

## API-Vorschlag und Abnahme

Als kleine, abwärtskompatible Erweiterung bietet sich `playSfx(song, { tailSeconds: 0.1 })` an. Das entspricht dem vorhandenen Begriff bei `renderSong`. Die Dauer gilt nach dem musikalischen Ende. Ein kurzer Fade verhindert Knackser. Der Aufrufer kennt den benötigten Raum für Release und Delay.

- Bisherige Aufrufe ohne Option behalten zwei Sekunden Ausklang. Musik, Übergänge, Loops, die vier Effektplätze und die bisherigen Songdateien bleiben unverändert.
- Die neue Option über `createAudioMixer`, `createPlayer`, die validierte Worklet-Nachricht und den Renderer durchreichen. Negative, nicht endliche und zu große Werte einheitlich ablehnen. Null und sehr kurze Werte dürfen keinen ungültigen Rampenfaktor erzeugen.
- Mit 100 ms Ausklang vor jedem Schritt der obigen Probe null aktive Effekte messen. Alle fünf Aufrufe müssen hörbare Samples erzeugen. Das letzte zusätzliche `render(200)` der Fehlerprobe entfällt bei diesem Test.
- In einer zweiten Probe 30 Sekunden lang Schritte alle 480 ms, Pendel jede Sekunde und eine längere Glocke mit Standardausklang überlagern. Im Mixer und im Browser alle Einsätze prüfen. Keine Übersteuerung, keine Aussetzer, kein fünfter gleichzeitiger Effektplatz. Den Test bei 44,1 und 48 kHz ausführen.
- Vier wirklich gleichzeitige lange Effekte belegen weiterhin vier Plätze. Den bisherigen Überlastfall sowie den unveränderten Ausklang eines Songs mit Delay separat prüfen.

## Historische Übergangslösung mit ChipCadence 0.2.0

Der Client renderte die zehn YAML-Klänge einmal über `renderSong` mit 100 ms Ausklang. `WalkingSounds` verwendete kurze `AudioBufferSourceNode`-Instanzen über einen eigenen GainNode im selben Audiokontext wie das Worklet. Seit 0.3.0 bestimmt das Spiel weiterhin Untergrund und Hörweite. ChipCadence übernimmt die komplette Wiedergabe.
