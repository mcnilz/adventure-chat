import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import test from "node:test";
import { createAudioMixer, inspectSong, loadSong } from "chipcadence";

const scoreUrl = new URL("../audio/reference/rooms.yaml", import.meta.url);
const rooms = ["lounge", "garden", "workshop", "harbour", "tour-map", "tour-depth", "tour-combined", "coastal-steps"];
const sampleRate = 48_000;

async function loadReferenceScore() {
    const source = await readFile(scoreUrl, "utf8");
    const score = await loadSong(source, path => readFile(new URL(path, scoreUrl), "utf8"), "rooms.yaml");
    assert.ok(score.ok, JSON.stringify(score.diagnostics));
    return score.value;
}

test("the reference score loads a full-length loop and all eight room scenes", async () => {
    const song = await loadReferenceScore();
    const inspection = inspectSong(song);
    assert.equal(inspection.formatVersion, "1.1.0");
    assert.deepEqual(Object.keys(song.scenes).sort(), [...rooms].sort());
    assert.ok(song.loop);
    assert.ok(inspection.durationSeconds >= 40);
});

function playScore(song, scene, onMarker, rate = sampleRate) {
    const mixer = createAudioMixer({ sampleRate: rate, onMarker });
    mixer.load(song);
    mixer.setLoop(true);
    mixer.setScene(scene);
    mixer.play();
    return mixer;
}

function renderThroughBar(mixer, song, bar) {
    renderThroughBeat(mixer, song, bar * song.beatsPerBar);
}

function renderThroughBeat(mixer, song, beat) {
    const frames = Math.round(beat * 60 / song.bpm * sampleRate) + 1 - mixer.state.frame;
    mixer.render(new Float32Array(frames), new Float32Array(frames));
}

test("rapid room requests reach the latest destination and return through the musical clock", async () => {
    const song = await loadReferenceScore();
    const markers = [];
    const mixer = playScore(song, "lounge", marker => markers.push(marker));
    try {
        renderThroughBar(mixer, song, 0);
        mixer.setScene("workshop");
        mixer.setScene("lounge");
        assert.equal(mixer.state.pendingScene, undefined);
        mixer.setScene("workshop");
        mixer.setScene("garden");
        assert.equal(mixer.state.pendingScene, "garden");
        renderThroughBar(mixer, song, 1);
        assert.ok(mixer.state.bridge, "the latest room request starts its bridge on the next bar");
        const gardenBridge = mixer.state.bridge;
        mixer.setScene("tour-map");
        mixer.setScene("lounge");
        assert.equal(mixer.state.bridge, gardenBridge, "the active bridge continues");
        renderThroughBar(mixer, song, 2);
        assert.equal(mixer.state.scene, "garden");
        assert.ok(mixer.state.bridge);
        assert.notEqual(mixer.state.bridge, gardenBridge);
        renderThroughBar(mixer, song, 3);
        assert.equal(mixer.state.scene, "lounge");
        assert.equal(mixer.state.pendingScene, undefined);
        assert.equal(markers.at(-1)?.row, 12, "the two bridges resume at the departure bar");
        renderThroughBar(mixer, song, 4);
        assert.equal(markers.at(-1)?.row, 24);
    } finally {
        mixer.dispose();
    }
});

test("the garden bridge can land on the downbeat of the next phrase", async () => {
    const song = await loadReferenceScore();
    const markers = [];
    const mixer = playScore(song, "lounge", marker => markers.push(marker));
    try {
        renderThroughBar(mixer, song, 2);
        mixer.setScene("garden");
        renderThroughBar(mixer, song, 3);
        assert.ok(mixer.state.bridge);
        renderThroughBar(mixer, song, 4);
        assert.equal(mixer.state.scene, "garden");
        assert.equal(mixer.state.entry, 1);
        assert.equal(mixer.state.row, 0);
        assert.equal(markers.at(-1)?.id, "eastWind1");
    } finally {
        mixer.dispose();
    }
});

test("each musical cue inserts on the beat and returns to the interrupted note grid", async () => {
    const song = await loadReferenceScore();
    for (const cue of ["discovery", "treasure", "regatta"]) {
        const mixer = playScore(song, "harbour");
        try {
            renderThroughBeat(mixer, song, 0);
            const openingPattern = mixer.state.pattern;
            mixer.playCue(cue, "beat", "insert");
            assert.equal(mixer.state.pendingCue, cue);
            renderThroughBeat(mixer, song, 1);
            assert.equal(mixer.state.cue, cue);
            assert.equal(mixer.state.row, 0);
            renderThroughBeat(mixer, song, 1 + song.beatsPerBar);
            assert.equal(mixer.state.cue, undefined);
            assert.equal(mixer.state.pattern, openingPattern);
            assert.equal(mixer.state.row, song.rowsPerBeat);
            assert.equal(mixer.state.scene, "harbour");
            renderThroughBeat(mixer, song, 2 * song.beatsPerBar);
            assert.equal(mixer.state.row, song.beatsPerBar * song.rowsPerBeat);
        } finally {
            mixer.dispose();
        }
    }
});

test("all eight arrangements render and loop with stereo balance and headroom", async t => {
    const song = await loadReferenceScore();
    const rate = 12_000;
    const { musicalFrames } = inspectSong(song, rate);
    const openings = new Set();
    for (const room of rooms) {
        let lastMarker;
        const mixer = playScore(song, room, marker => { lastMarker = marker; }, rate);
        try {
            const openingPattern = mixer.state.pattern;
            openings.add(openingPattern);
            let peak = 0;
            let leftPower = 0;
            let rightPower = 0;
            for (let frame = 0; frame < musicalFrames; frame += rate) {
                const left = new Float32Array(Math.min(rate, musicalFrames - frame));
                const right = new Float32Array(left.length);
                mixer.render(left, right);
                for (let i = 0; i < left.length; i++) {
                    peak = Math.max(peak, Math.abs(left[i]), Math.abs(right[i]));
                    leftPower += left[i] ** 2;
                    rightPower += right[i] ** 2;
                }
            }
            const leftRms = Math.sqrt(leftPower / musicalFrames);
            const rightRms = Math.sqrt(rightPower / musicalFrames);
            t.diagnostic(`${room} peak ${peak.toFixed(3)}, left RMS ${leftRms.toFixed(3)}, right RMS ${rightRms.toFixed(3)}`);
            assert.ok(peak >= 0.28 && peak <= 0.65, `${room} has audible signal and leaves SFX headroom`);
            assert.ok(Math.min(leftRms, rightRms) > 0.035, `${room} keeps both channels audible`);
            assert.ok(Math.max(leftRms, rightRms) / Math.min(leftRms, rightRms) < 1.4, `${room} is balanced`);
            mixer.render(new Float32Array(1), new Float32Array(1));
            assert.equal(lastMarker?.frame, musicalFrames, `${room} loops on the following sample`);
            assert.equal(mixer.state.pattern, openingPattern);
            assert.equal(mixer.state.stolenVoices, 0);
        } finally {
            mixer.dispose();
        }
    }
    assert.equal(openings.size, rooms.length, "each room opens with its own arrangement");
});
