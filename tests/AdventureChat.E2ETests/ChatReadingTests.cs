using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

[TestFixture]
public class ChatReadingTests
{
    private TestServerFixture _server = null!;
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    [OneTimeSetUp]
    public async Task Start()
    {
        _server = new TestServerFixture();
        await _server.StartAsync();
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
    }

    [OneTimeTearDown]
    public async Task Stop()
    {
        await _browser.DisposeAsync();
        _playwright.Dispose();
        await _server.DisposeAsync();
    }

    [Test]
    public async Task GameAndChat_ExchangeKeyboardFocus_AndKeepTheDraft()
    {
        await using var context = await _browser.NewContextAsync();
        var page = await EnterGame(context, "Dana");
        var canvas = page.Locator("#game-canvas");
        var input = page.Locator("#chat-input");
        var scale = page.Locator("#game-scale");
        const string draft = "Dieser Entwurf bleibt erhalten.";

        await scale.FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(scale).ToHaveAttributeAsync("aria-pressed", "true");
        await Assertions.Expect(scale).ToBeFocusedAsync();

        await canvas.FocusAsync();
        await page.Keyboard.PressAsync("Shift+Enter");
        await Assertions.Expect(canvas).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(input).ToBeFocusedAsync();
        await page.Keyboard.TypeAsync(draft);
        await page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(canvas).ToBeFocusedAsync();
        await Assertions.Expect(input).ToHaveValueAsync(draft);

        await page.Keyboard.DownAsync("Enter");
        await page.Keyboard.DownAsync("Enter");
        await page.Keyboard.UpAsync("Enter");
        await Assertions.Expect(input).ToBeFocusedAsync();
        await Assertions.Expect(input).ToHaveValueAsync(draft);
        await page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(page.Locator(".chat-text").Last).ToHaveTextAsync(draft);
        await Assertions.Expect(input).ToHaveValueAsync("");
    }

    [Test]
    public async Task ReadingEarlierMessages_KeepsTheScrollPosition_AndCanReturnToTheEnd()
    {
        await using var readerContext = await _browser.NewContextAsync();
        await using var senderContext = await _browser.NewContextAsync();
        var reader = await EnterGame(readerContext, "Leserin");
        var sender = await EnterGame(senderContext, "Schreiber");
        var history = reader.Locator("#chat-messages");
        var messages = history.Locator(".chat-text");
        var catchUp = reader.Locator("#chat-catch-up");
        const string story = "Ein langer Brief aus der Taverne mit Neuigkeiten von der Reise und einem Gruß an die Werkstatt. Die nächsten Stationen liegen hinter dem Garten und ganz am Ende des Pfads.";

        for (var index = 1; index <= 4; index++)
        {
            var message = $"{index}. {story}";
            await Send(sender, message);
            await Assertions.Expect(messages.Last).ToHaveTextAsync(message);
        }

        await reader.WaitForFunctionAsync("""
            () => {
                const history = document.querySelector('#chat-messages');
                return history.scrollHeight > history.clientHeight + 10 &&
                    history.scrollHeight - history.clientHeight - history.scrollTop <= 1;
            }
            """);
        await Assertions.Expect(catchUp).ToBeHiddenAsync();

        await history.HoverAsync();
        await reader.Mouse.WheelAsync(0, -600);
        await reader.WaitForFunctionAsync("() => document.querySelector('#chat-messages').scrollTop <= 1");
        await Assertions.Expect(catchUp).ToBeVisibleAsync();
        await Assertions.Expect(catchUp).ToHaveTextAsync("Zum Ende");
        var readingPosition = await history.EvaluateAsync<double>("element => element.scrollTop");

        const string received = "Die anderen schreiben weiter.";
        await Send(sender, received);
        await Assertions.Expect(messages.Last).ToHaveTextAsync(received);
        await Assertions.Expect(catchUp).ToHaveTextAsync("Neue Nachrichten · Zum Ende");
        Assert.That(await history.EvaluateAsync<double>("element => element.scrollTop"), Is.EqualTo(readingPosition).Within(1));

        const string written = "Auch die eigene Nachricht bewegt den Verlauf nicht.";
        await Send(reader, written);
        await Assertions.Expect(messages.Last).ToHaveTextAsync(written);
        Assert.That(await history.EvaluateAsync<double>("element => element.scrollTop"), Is.EqualTo(readingPosition).Within(1));

        await catchUp.FocusAsync();
        await reader.Keyboard.PressAsync("Enter");
        await Assertions.Expect(history).ToBeFocusedAsync();
        await Assertions.Expect(catchUp).ToBeHiddenAsync();
        Assert.That(await history.EvaluateAsync<double>("element => element.scrollHeight - element.clientHeight - element.scrollTop"), Is.LessThanOrEqualTo(1));

        const string following = "Am Ende folgt der Verlauf wieder.";
        await Send(reader, following);
        await Assertions.Expect(messages.Last).ToHaveTextAsync(following);
        await Assertions.Expect(catchUp).ToBeHiddenAsync();
        Assert.That(await history.EvaluateAsync<double>("element => element.scrollHeight - element.clientHeight - element.scrollTop"), Is.LessThanOrEqualTo(1));

        await history.FocusAsync();
        await reader.Keyboard.PressAsync("Home");
        await Assertions.Expect(catchUp).ToBeVisibleAsync();
        await Assertions.Expect(catchUp).ToHaveTextAsync("Zum Ende");
        await reader.Keyboard.PressAsync("End");
        await Assertions.Expect(catchUp).ToBeHiddenAsync();
    }

    private async Task<IPage> EnterGame(IBrowserContext context, string name)
    {
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{_server.BaseUrl}?name={name}");
        await Assertions.Expect(page.Locator("#chat-input")).ToBeEnabledAsync();
        return page;
    }

    private static async Task Send(IPage page, string message)
    {
        var input = page.Locator("#chat-input");
        await input.FillAsync(message);
        await input.PressAsync("Enter");
    }
}
