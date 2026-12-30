using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;
using static AdventureChat.E2ETests.NightRegattaTests;

namespace AdventureChat.E2ETests;

public class SailTests
{
    [Test]
    public async Task OnlySuccessfulOpeningAnimatesSailAndActorUntilTheTargetOrAnotherAction()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("sail");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var winch = (240, 245);
        await VisibleFrame(page, 0);
        await Verb(page, "Öffne", winch);
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Vollmond')");
        await VisibleFrame(page, 0);
        await Verb(page, "Schau an", (496, 34));
        await Verb(page, "Öffne", winch);
        await ExpectState(page, "sail", "raised");
        for (var frame = 1; frame <= 4; frame++)
            await VisibleFrame(page, frame);

        var late = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        await VisibleFrame(late, 4);
        await Verb(page, "Schließe", winch);
        await VisibleFrame(late, 0);
        await Verb(page, "Öffne", winch);
        await VisibleFrame(page, 1);
        await Verb(page, "Schließe", winch);
        await ExpectState(late, "sail", "furled");
        await VisibleFrame(late, 0);
    }

    private static async Task VisibleFrame(IPage page, int frame)
    {
        await using var images = await page.EvaluateHandleAsync("""
            async frame => {
              async function load(file) {
                const image = new Image();
                image.src = '/world-assets/sail/images/' + file + '.png';
                await image.decode();
                return image;
              }
              return { frame, sail: await load('sail-' + frame), actor: await load('workshop-mara-gesture') };
            }
            """, frame);
        await page.WaitForFunctionAsync("""
            ({ frame, sail, actor }) => {
              const scene = document.querySelector('#game-canvas').getContext('2d');
              function matches(image, x, y, width, height, column = 0) {
                const expected = new OffscreenCanvas(width, height).getContext('2d');
                expected.imageSmoothingEnabled = false;
                const size = column ? image.height : image.width;
                expected.drawImage(image, Math.max(0, column - 1) * size, 0, size, image.height, 0, 0, width, height);
                const reference = expected.getImageData(0, 0, width, height).data;
                const actual = scene.getImageData(x, y, width, height).data;
                for (let i = 0; i < reference.length; i += 4) {
                  // Leave the left edge of the sail clear for the speech bubble.
                  if (reference[i + 3] !== 255 || (image === sail && i / 4 % width < 64)) continue;
                  for (let c = 0; c < 3; c++) if (actual[i + c] !== reference[i + c]) return false;
                }
                return true;
              }
              if (!matches(sail, 215, 48, 196, 224)) return false;
              if (frame === 0 || frame === 4) return true;
              const foot = window.__ADVENTURE_GAME__.character.position;
              return matches(actor, Math.round(foot.x) - 48, Math.round(foot.y) - 96, 96, 96, frame);
            }
            """, images, new() { Timeout = 6000 });
    }
}
