import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import test from "node:test";
import { inspectSong, loadSong, renderSong } from "chipcadence";

async function checkEffect(id, { minimumPeak = 0.22, maximumPeak = 0.65, maximumDuration = 1.2,
    title } = {}) {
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
    if (title) assert.equal(song.value.title, title);
    assert.ok(inspection.durationSeconds <= maximumDuration, `${id} exceeds ${maximumDuration}s`);

    const audio = renderSong(song.value, { maxVoices: 8, tailSeconds: 0.75 });
    assert.equal(audio.nonFiniteSamples, 0);
    assert.equal(audio.clippedSamples, 0);
    assert.equal(audio.stolenVoices, 0);
    assert.ok(
        audio.peak >= minimumPeak && audio.peak <= maximumPeak,
        `${id} peak ${audio.peak.toFixed(3)} is outside ${minimumPeak}–${maximumPeak}`,
    );
    return audio;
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

for (const material of ["wood", "stone", "grass", "earth"]) {
    for (const variant of ["a", "b"]) {
        const id = `step-${material}-${variant}`;
        test(`${id} is a quiet one-shot`, async () => {
            await checkEffect(id, { minimumPeak: 0.035, maximumPeak: 0.12, maximumDuration: 0.16, title: id });
        });
    }
}

for (const id of ["clock-tick", "clock-tock"]) {
    test(`${id} renders below the footsteps`, async () => {
        await checkEffect(id, { minimumPeak: 0.009, maximumPeak: 0.032, maximumDuration: 0.11, title: id });
    });
}

// Measure tonal peaks in the first 100 ms. The old steps rang on paving
// and had a pronounced drum note on wooden floors.
async function checkFootstepTones(material, lowestHz) {
    for (const id of [`step-${material}-a`, `step-${material}-b`]) {
        const { left, sampleRate, peak } = await checkEffect(id, { minimumPeak: 0.035, maximumPeak: 0.12 });
        const samples = left.subarray(0, sampleRate / 10);
        const energy = samples.reduce((sum, v) => sum + v * v, 0);
        let bassShare = 0;
        for (let hz = lowestHz; hz <= 1200; hz += 10) {
            let real = 0, imaginary = 0;
            for (let i = 0; i < samples.length; i++) {
                const phase = i * 2 * Math.PI * hz / sampleRate;
                real += samples[i] * Math.cos(phase);
                imaginary += samples[i] * Math.sin(phase);
            }
            const share = 2 * (real * real + imaginary * imaginary) / (samples.length * energy);
            if (hz < 240) bassShare += share;
            assert.ok(share < 0.1, `${id}: ${hz} Hz carries ${(share * 100).toFixed(1)}% of the energy`);
        }
        if (material === "wood") assert.ok(bassShare < 0.25, `${id}: excessive bass energy`);
        assert.ok(peak <= 0.055, `${id}: peak ${peak.toFixed(3)}`);
    }
}

test("stone footsteps stay quiet without a ringing midrange note", () => checkFootstepTones("stone", 200));
test("wood footsteps avoid a strong drum note", () => checkFootstepTones("wood", 10));
