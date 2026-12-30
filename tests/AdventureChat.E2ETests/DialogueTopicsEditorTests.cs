using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class DialogueTopicsEditorTests
{
    [Test]
    public async Task EditAndReopenNelasFollowUpThenTryAnUnsavedReplyWithoutChangingTheLiveConversation()
    {
        await using var server = ReferenceWorkshopTests.CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1500, Height = 940 } });
        await editor.GotoAsync(server.BaseUrl + "/editor.html?worldId=reference");
        await editor.SelectOptionAsync("#room-select", "lounge");
        await Assertions.Expect(editor.Locator("#input-id")).ToHaveValueAsync("lounge");
        await Assertions.Expect(editor.Locator("#room-dialogues")).ToBeHiddenAsync();
        await editor.SelectOptionAsync("#world-format", "1.23.0");
        var panel = editor.Locator("#room-dialogues");
        var options = panel.GetByLabel("Frage auswählen");
        await options.SelectOptionAsync("1");
        await Assertions.Expect(panel.GetByLabel("Fragetext")).ToHaveValueAsync("Wo ist der Garten?");
        await panel.GetByLabel("Zielthema").FillAsync("weg");
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(panel.GetByRole(AriaRole.Alert)).ToContainTextAsync("Zielthema „weg“ fehlt");
        await panel.GetByRole(AriaRole.Button, new() { Name = "Frage hinzufügen" }).ClickAsync();
        await panel.GetByLabel("Thema", new() { Exact = true }).FillAsync("weg");
        await panel.GetByLabel("Fragetext").FillAsync("Und nach der Tür?");
        await panel.GetByLabel("Standardantwort").FillAsync("Folge den Rosen.");
        await panel.GetByLabel("Zielthema").FillAsync("start");
        await panel.GetByRole(AriaRole.Button, new() { Name = "Zeile hinzufügen" }).ClickAsync();
        var line = panel.GetByLabel("Zeilentext 1");
        await line.FillAsync("Danke für den Tipp!");
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("Validierung erfolgreich");
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#status-banner"))
            .ToContainTextAsync("erfolgreich atomar gespeichert", new() { Timeout = 30000 });
        await editor.ReloadAsync();
        await editor.SelectOptionAsync("#room-select", "lounge");
        await Assertions.Expect(editor.Locator("#input-id")).ToHaveValueAsync("lounge");
        await Assertions.Expect(editor.Locator("#world-format")).ToHaveValueAsync("1.23.0");
        await options.SelectOptionAsync(new SelectOptionValue { Label = "[weg] Und nach der Tür? → start" });
        await Assertions.Expect(line).ToHaveValueAsync("Danke für den Tipp!");
        await line.FillAsync("Das merke ich mir!");
        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        await editor.SelectOptionAsync("#preview-verb", "talk");
        await DynamicNavigationTests.ClickCanvas(editor, 112, 225);
        await FollowPath(editor, "Das merke ich mir!");
        var live = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        await NpcDialogueTests.Speak(live);
        await FollowPath(live, "Danke für den Tipp!");
    }

    private static async Task FollowPath(IPage page, string expected)
    {
        var opening = page.GetByRole(AriaRole.Button, new() { Name = "Wo ist der Garten?", Exact = true });
        var followUp = page.GetByRole(AriaRole.Button, new() { Name = "Und nach der Tür?", Exact = true });
        var advance = page.Locator("#npc-advance");
        await Assertions.Expect(opening).ToBeVisibleAsync();
        await Assertions.Expect(followUp).ToHaveCountAsync(0);
        await opening.ClickAsync();
        await advance.ClickAsync();
        await advance.ClickAsync();
        await followUp.ClickAsync();
        await advance.ClickAsync();
        await Assertions.Expect(advance).ToContainTextAsync("Folge den Rosen.");
        await advance.ClickAsync();
        await Assertions.Expect(advance).ToContainTextAsync(expected);
        await advance.ClickAsync();
        await Assertions.Expect(opening).ToBeVisibleAsync();
    }
}
