import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import test from "node:test";
import { inspectSong, loadSong, renderSong } from "chipcadence";

async function checkEffect(id, { minimumPeak = 0.22, maximumPeak = 0.65 } = {}) {
    const url = new URL(`../audio/reference/sfx/${id}.yaml`, import.meta.url);
    const song = await loadSong(
        await readFile(url, "utf8"),
        path => readFile(new URL(path, url), "utf8"),
        `${id}.yaml`,
    );
    assert.ok(song.ok, JSON.stringify(song.diagnostics));

    const inspection = inspectSong(song.value);
    assert.equal(inspection.formatVersion, "1.1.0");
    assert.equal(song.value.loop, undefined);
    assert.ok(inspection.durationSeconds <= 1.2, `${id} is longer than a one-shot effect`);

    const audio = renderSong(song.value, { maxVoices: 8, tailSeconds: 0.75 });
    assert.equal(audio.nonFiniteSamples, 0);
    assert.equal(audio.clippedSamples, 0);
    assert.equal(audio.stolenVoices, 0);
    assert.ok(
        audio.peak >= minimumPeak && audio.peak <= maximumPeak,
        `${id} peak ${audio.peak.toFixed(3)} is outside ${minimumPeak}–${maximumPeak}`,
    );
}

for (const id of ["door-open", "door-close", "gate-open", "gate-close", "wood", "sit", "switch"]) {
    test(`${id} renders as a short mechanical effect with headroom`, async () => {
        await checkEffect(id);
    });
}

for (const id of ["bell", "paper", "success", "horn-short", "signal"]) {
    test(`${id} renders as a short one-shot with headroom`, async () => {
        await checkEffect(id);
    });
}

test("UI feedback renders at a lower peak than the room effects", async () => {
    await checkEffect("ui", { minimumPeak: 0.06, maximumPeak: 0.18 });
});
