using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class GullMailTests
{
    private static readonly (int X, int Y) Post = (54, 202);
    private static readonly (int X, int Y) Gull = (578, 255);
    private static readonly (int X, int Y) Horn = (557, 248);
    private const string HarbourExitPresent = "window.__ADVENTURE_GAME__.room.exits.some(exit => exit.id === 'to-harbour')";

    [Test]
    public async Task TwoPlayers_SendTheRightParcelAndSoundTheHarbourHorn()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var sender = await JoinWorkshop(browser, server.BaseUrl, "mara");
        var receiver = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        await ClickCanvas(receiver, 572, 215);
        await receiver.WaitForFunctionAsync("window.__ADVENTURE_GAME__.room.id === 'garden'");
        await ExpectState(sender, "pneumatic-post", "closed");
        await ExpectState(receiver, "post-gull", "waiting");
        Assert.That(await receiver.EvaluateAsync<bool>(HarbourExitPresent), Is.False);

        await ActAtGull(receiver, "Öffnen", "snap");
        await ActAtPost(sender, "Öffnen", "mug");
        await ActAtPost(sender, "Benutzen", "bar");
        await ExpectRemark(sender, "Nela schickt ihn zurück");
        await ExpectState(receiver, "post-gull", "snap");

        await ActAtPost(sender, "Drücken", "anchor");
        await ActAtPost(sender, "Benutzen", "harbour");
        await ExpectState(receiver, "post-gull", "snap");

        await ActAtPost(sender, "Ziehen", "mug");
        await ActAtPost(sender, "Drücken", "anchor");
        await ActAtPost(sender, "Ziehen", "mug");
        await ActAtPost(sender, "Drücken", "anchor");
        await ActAtPost(sender, "Drücken", "moon");
        await ActAtPost(sender, "Ziehen", "anchor");
        await ActAtPost(sender, "Drücken", "moon");
        await ActAtPost(sender, "Benutzen", "sent");
        await ExpectState(receiver, "post-gull", "parcel");

        await ActAtGull(receiver, "Öffnen", "gulp");
        await ExpectRemark(receiver, "Nachschub");
        await ActAtGull(receiver, "Drücken", "parcel");
        await ActAtGull(receiver, "Ziehen", "extended");
        await ActAtGull(receiver, "Öffnen", "free");
        Assert.That(await receiver.EvaluateAsync<bool>(HarbourExitPresent), Is.False);
        await ActAtGull(receiver, "Öffnen", "letter");
        Assert.That(await sender.EvaluateAsync<string>("window.__ADVENTURE_GAME__.room.id"), Is.EqualTo("workshop"));
        await ExpectState(sender, "pneumatic-post", "sent");

        await Verb(receiver, "Ansehen", Gull);
        await receiver.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Briefträger')");
        await receiver.ScreenshotAsync(new()
        {
            Path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "gull-mail-letter.png")
        });

        await receiver.WaitForFunctionAsync(HarbourExitPresent);
        await ClickCanvas(receiver, 328, 158);
        await receiver.WaitForFunctionAsync("window.__ADVENTURE_GAME__.room.id === 'harbour'");
        await ExpectState(receiver, "foghorn", "idle");
        await ActAtHorn(receiver, "Ziehen", "pumped");
        await ActAtHorn(receiver, "Drücken", "hiss");
        await ActAtHorn(receiver, "Öffnen", "uncorked");
        await ActAtHorn(receiver, "Ziehen", "ready");
        await ActAtHorn(receiver, "Drücken", "sounded");
        await ExpectRemark(receiver, "Der Turm leuchtet");
        await receiver.WaitForFunctionAsync("""
            () => {
              const context = document.getElementById('game-canvas').getContext('2d');
              const [red, green, blue, alpha] = context.getImageData(468, 135, 1, 1).data;
              return red === 255 && green === 245 && blue === 191 && alpha === 255;
            }
            """);
        await receiver.ScreenshotAsync(new()
        {
            Path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "gull-mail-harbour.png")
        });

        await ActAtHorn(receiver, "Schließen", "idle");
        await receiver.WaitForFunctionAsync("""
            () => document.getElementById('game-canvas').getContext('2d').getImageData(468, 135, 1, 1).data[0] < 100
            """);
        await ClickCanvas(receiver, 65, 176);
        await receiver.WaitForFunctionAsync("window.__ADVENTURE_GAME__.room.id === 'garden'");
        await ExpectState(receiver, "post-gull", "letter");
        await ActAtGull(receiver, "Schließen", "waiting");
        Assert.That(await receiver.EvaluateAsync<bool>(HarbourExitPresent), Is.False);
        await ExpectState(sender, "pneumatic-post", "closed");
    }

    [Test]
    public async Task KnutRewardsTheWakeUpCallAndTheHornPreservesChat()
    {
        await using var server = CreateReferenceCopy();
        var manifest = Path.Combine(server.TempRoot, "world/world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("startRoom: lounge", "startRoom: harbour"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "joris");
        var reward = page.GetByRole(AriaRole.Button, new() { Name = "Bekomme ich jetzt einen Orden?" });
        await NpcDialogueTests.Speak(page, 224, 233, "Knut");
        await Assertions.Expect(page.Locator("#npc-dialogue")).ToBeVisibleAsync();
        await Assertions.Expect(reward).ToHaveCountAsync(0);
        await Ask(page, "Warum ist der Leuchtturm dunkel?", "Der Wärter schläft.", "Nebelhorn", "Korken");

        await Act(page, "Benutzen", (468, 135), "beacon", "snoring");
        await ExpectRemark(page, "Echo");
        await ActAtHorn(page, "Ziehen", "pumped");
        await Verb(page, "Schließen", Horn);
        await ExpectRemark(page, "Das geht nicht.");
        await ActAtHorn(page, "Öffnen", "ready");
        await ExpectRemark(page, "Zählt Schnarchen?");
        await page.FillAsync("#chat-input", "Ohren zu!");
        await page.PressAsync("#chat-input", "Enter");
        await ExpectRemark(page, "Ohren zu!");
        await ActAtHorn(page, "Benutzen", "sounded");
        await ExpectState(page, "beacon", "lit");
        Assert.That(await page.EvaluateAsync<string>("window.__ADVENTURE_GAME__.character.speechBubble?.text"),
            Is.EqualTo("Ohren zu!"));
        await NpcDialogueTests.Speak(page, 224, 233, "Knut");
        await Ask(page, "Bekomme ich jetzt einen Orden?", "Weckmeister");
    }

    private static async Task Ask(IPage page, string question, params string[] lines)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = question, Exact = true }).ClickAsync();
        foreach (var line in lines)
        {
            await page.Keyboard.PressAsync(".");
            await Assertions.Expect(page.Locator("#npc-reply")).ToContainTextAsync(line);
        }
        await page.Keyboard.PressAsync("Escape");
    }

    private static Task ExpectRemark(IPage page, string text) => page.WaitForFunctionAsync(
        "text => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes(text)", text);

    private static Task ActAtPost(IPage page, string verb, string state) =>
        Act(page, verb, Post, "pneumatic-post", state);

    private static Task ActAtGull(IPage page, string verb, string state) =>
        Act(page, verb, Gull, "post-gull", state);

    private static Task ActAtHorn(IPage page, string verb, string state) =>
        Act(page, verb, Horn, "foghorn", state);

    private static async Task Act(IPage page, string verb, (int X, int Y) point, string objectId, string state)
    {
        await Verb(page, verb, point);
        await ExpectState(page, objectId, state);
        await Assertions.Expect(page.Locator("#verb-bar [data-verb=walk]")).ToHaveAttributeAsync("aria-pressed", "true");
    }

    private static Task ExpectState(IPage page, string objectId, string state) => page.WaitForFunctionAsync("""
        ({ objectId, state }) => window.__ADVENTURE_GAME__.state.objectStates.get(objectId) === state
        """, new { objectId, state });
}
