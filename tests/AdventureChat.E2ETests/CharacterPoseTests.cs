using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class CharacterPoseTests
{
    [Test]
    public async Task PlayableFigures_StandCompactlyAndKeepASidewaysStrideInBothPerspectives()
    {
        await using var server = ReferenceWorkshopTests.CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        var poses = await page.EvaluateAsync<JsonElement>("""
            async () => {
              const { CharacterRenderer } = await import('/js/rendering/character-renderer.js');
              const { characters } = await (await fetch('/api/worlds/reference/characters')).json();
              const figures = characters.filter(appearance => !appearance.npcOnly);
              const nativeSize = 128;
              const canvas = document.createElement('canvas');
              canvas.width = canvas.height = nativeSize;
              const context = canvas.getContext('2d');
              const renderer = new CharacterRenderer();
              const results = [];

              function measureShoes(figure, room) {
                context.clearRect(0, 0, nativeSize, nativeSize);
                renderer.drawCharacter(context, figure, true, room, false);
                const strideBand = 24;
                const shoeBand = 8;
                const pixels = context.getImageData(0, nativeSize - strideBand, nativeSize, strideBand).data;
                let minX = nativeSize, maxX = -1, strideMinX = nativeSize, strideMaxX = -1;
                let groundContact = false, leftContact = false, rightContact = false;
                for (let y = 0; y < strideBand; y++) {
                  for (let x = 0; x < nativeSize; x++) {
                    if (pixels[(y * nativeSize + x) * 4 + 3] < 128) continue;
                    strideMinX = Math.min(strideMinX, x);
                    strideMaxX = Math.max(strideMaxX, x);
                    if (y < strideBand - shoeBand) continue;
                    minX = Math.min(minX, x);
                    maxX = Math.max(maxX, x);
                    if (y === strideBand - 1) groundContact = true;
                    if (y >= strideBand - 3) {
                      if (x <= nativeSize / 2 - 3) leftContact = true;
                      if (x >= nativeSize / 2 + 3) rightContact = true;
                    }
                  }
                }
                return { width: Math.max(0, maxX - minX + 1), strideWidth: Math.max(0, strideMaxX - strideMinX + 1),
                  groundContact, leftContact, rightContact };
              }

              for (const roomId of ['lounge', 'tour-map']) {
                const definition = await (await fetch('/api/worlds/reference/rooms/' + roomId)).json();
                const room = { ...definition, actorHeight: nativeSize, depthScale: null };
                const topDown = room.perspective === 'top-down';
                for (const appearance of figures) {
                  const image = topDown ? appearance.topDownImageUrl : appearance.imageUrl;
                  if (!image) throw new Error(`Missing figure art for ${appearance.id} in ${roomId}`);
                  await renderer.prepare(image);
                  for (const facing of ['right', 'left', 'up', 'down']) {
                    const figure = { appearance, position: { x: nativeSize / 2, y: nativeSize }, facing,
                      state: 'idle', walkFrame: 0 };
                    const standing = measureShoes(figure, room);
                    const walkWidths = [1, 2, 3].map(walkFrame =>
                      measureShoes({ ...figure, state: 'walk', walkFrame }, room).strideWidth);
                    results.push({ figure: appearance.id, roomId, topDown, facing, standing, walkWidths });
                  }
                }
              }
              return results;
            }
            """);

        var samples = poses.EnumerateArray().ToArray();
        Assert.That(samples, Has.Length.EqualTo(32));
        Assert.That(samples.Select(pose => pose.GetProperty("figure").GetString()).Distinct(),
            Is.EquivalentTo(new[] { "mara", "bruno", "tilda", "joris" }));
        foreach (var pose in samples)
        {
            var standing = pose.GetProperty("standing");
            var width = standing.GetProperty("width").GetInt32();
            Assert.That(standing.GetProperty("groundContact").GetBoolean(), Is.True, pose.ToString());
            Assert.That(width, Is.InRange(1, 40), pose.ToString());
            var topDown = pose.GetProperty("topDown").GetBoolean();
            Assert.That(topDown, Is.EqualTo(pose.GetProperty("roomId").GetString() == "tour-map"));
            if (pose.GetProperty("facing").GetString() is "up" or "down")
            {
                if (topDown) continue;
                Assert.That(standing.GetProperty("leftContact").GetBoolean(), Is.True, pose.ToString());
                Assert.That(standing.GetProperty("rightContact").GetBoolean(), Is.True, pose.ToString());
            }
            else
            {
                var maxStride = pose.GetProperty("walkWidths").EnumerateArray().Max(frame => frame.GetInt32());
                Assert.That(maxStride, Is.GreaterThan(standing.GetProperty("strideWidth").GetInt32()), pose.ToString());
            }
        }
    }

    [Test]
    public async Task Movement_DrawsTheFirstStepImmediatelyAndReturnsToNeutralAtRest()
    {
        await using var server = ReferenceWorkshopTests.CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        var poses = await page.EvaluateAsync<JsonElement>("""
            async () => {
              const { CharacterRenderer } = await import('/js/rendering/character-renderer.js');
              const { assignPathToCharacter, updateCharacterMovement } = await import('/js/simulation/movement.js');
              const catalog = await (await fetch('/api/worlds/reference/characters')).json();
              const appearance = catalog.characters.find(candidate => candidate.id === catalog.defaultCharacterId);
              const canvas = document.createElement('canvas');
              canvas.width = 400;
              canvas.height = 140;
              const context = canvas.getContext('2d');
              const renderer = new CharacterRenderer();
              await renderer.prepare(appearance.imageUrl);
              const figure = { appearance, position: { x: 80, y: 135 }, facing: 'right', speed: 130,
                state: 'idle', walkFrame: 0, frameTimer: 0, target: null, waypoints: [] };
              const render = (actor = figure) => {
                context.clearRect(0, 0, canvas.width, canvas.height);
                renderer.drawCharacter(context, actor, true, { actorHeight: 128 }, false);
                return context.getImageData(Math.round(actor.position.x) - 64, 7, 128, 128).data.join(',');
              };

              const neutral = render();
              const firstStep = render({ ...figure, state: 'walk', walkFrame: 1 });
              assignPathToCharacter(figure, [figure.position, { x: 260, y: 135 }]);
              updateCharacterMovement(figure, 0.016);
              const startsWithAStep = figure.position.x > 80 && firstStep !== neutral && render() === firstStep;

              updateCharacterMovement(figure, 0.13);
              const nextStep = render();
              assignPathToCharacter(figure, [figure.position, { x: figure.position.x + 1, y: 135 }, { x: 260, y: 135 }]);
              updateCharacterMovement(figure, 0.016);
              const keepsItsStepOnReroute = nextStep !== firstStep && render() === nextStep;

              updateCharacterMovement(figure, 2);
              const arrivesInNeutral = figure.position.x === 260 && render() === neutral;
              assignPathToCharacter(figure, [figure.position, { x: 300, y: 135 }]);
              updateCharacterMovement(figure, 0.05);
              assignPathToCharacter(figure, [figure.position]);
              const stopsInNeutral = render() === neutral;
              assignPathToCharacter(figure, [figure.position, { x: 300, y: 135 }]);
              updateCharacterMovement(figure, 0.09);
              const restartsWithAStep = render() === firstStep;
              return { startsWithAStep, keepsItsStepOnReroute, arrivesInNeutral, stopsInNeutral, restartsWithAStep };
            }
            """);
        foreach (var check in new[] { "startsWithAStep", "keepsItsStepOnReroute", "arrivesInNeutral",
                     "stopsInNeutral", "restartsWithAStep" })
            Assert.That(poses.GetProperty(check).GetBoolean(), Is.True, check);
    }
}
