using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class ActionRequirementContentTests
{
    private static readonly string Fixture = Path.GetFullPath(Path.Combine(
        TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
    private string _root = null!;

    [SetUp]
    public void CopyWorld()
    {
        _root = Path.Combine(Path.GetTempPath(), $"action-requirements-{Guid.NewGuid():N}");
        foreach (var file in Directory.GetFiles(Fixture, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(_root, Path.GetRelativePath(Fixture, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
        Replace("world.yaml", "1.6.0", "1.20.0");
        Replace("rooms/next.yaml", "name: Offen,", "name: Offen, inventoryItem: { id: key, name: Schlüssel, description: Messing, image: assets/images/table.png },");
        Replace("rooms/next.yaml", "name: Öffnen,", "name: Öffnen, grantDiscovery: gate-opened,");
        File.AppendAllText(Path.Combine(_root, "rooms/next.yaml"), """

            details:
              - name: Stern
                x: 10
                y: 10
                width: 15
                height: 15
                description: Das Zeichen.
                discovery: { id: star, knownDescription: Schon gesehen. }
            """);
    }

    [TearDown]
    public void DeleteCopy() => Directory.Delete(_root, recursive: true);

    [Test]
    public void LoadResolvesBothDiscoverySourcesItemsAndOtherRoomsInAuthorOrder()
    {
        SetActionFields("grantDiscovery: switched\n          requirements:\n" +
            "            - { hint: Tor prüfen, anyOf: [{ room: next, object: gate, state: open }, { item: key }] }\n" +
            "            - { hint: Auf Zeichen achten, anyOf: [{ discovery: gate-opened }, { discovery: star }] }");
        var action = ReadSwitch(_root);
        Assert.That(action.GrantDiscovery, Is.EqualTo("switched"));
        Assert.That(action.Requirements!.Select(group => group.Hint), Is.EqualTo(new[] { "Tor prüfen", "Auf Zeichen achten" }));
        Assert.That(action.Requirements![0].AnyOf[1].Item, Is.EqualTo("key"));
        Assert.That(action.Requirements[1].AnyOf[0].Discovery, Is.EqualTo("gate-opened"));
    }

    [TestCase("{ room: absent, object: gate, state: open }")]
    [TestCase("{ room: next, object: chair, state: open }")]
    [TestCase("{ room: next, object: gate, state: table }")]
    [TestCase("{ item: missing }")]
    [TestCase("{ discovery: missing }")]
    public void LoadRejectsUnknownReferencesEvenAfterAValidAlternative(string option)
    {
        SetActionFields("requirements: [{ hint: Prüfen, anyOf: [{ item: key }, " + option + "] }]");
        var error = Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_root).LoadRooms());
        Assert.That(error!.Message, Does.Contain("switch-on").And.Contain("unknown"));
    }

    [TestCase("grantDiscovery: 'bad id'")]
    [TestCase("requirements: []")]
    [TestCase("requirements: [{ hint: Prüfen, anyOf: [] }]")]
    [TestCase("requirements: [{ hint: ' ', anyOf: [{ item: key }] }]")]
    [TestCase("requirements: [{ hint: Prüfen, anyOf: [{ room: next, object: gate }] }]")]
    [TestCase("requirements: [{ hint: Prüfen, anyOf: [{ item: key, discovery: star }] }]")]
    [TestCase("requirements: [{ hint: Prüfen, anyOf: [{ expression: true }] }]")]
    public void LoadRejectsInvalidActionFields(string fields)
    {
        SetActionFields(fields);
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_root).LoadRooms());
    }

    [TestCase(8, 8, 200, true)]
    [TestCase(9, 1, 1, false)]
    [TestCase(1, 9, 1, false)]
    [TestCase(1, 1, 201, false)]
    public void LoadBoundsGroupsAlternativesAndHintLength(int groups, int options, int length, bool valid)
    {
        var alternatives = string.Join(", ", Enumerable.Repeat("{ item: key }", options));
        var group = "{ hint: " + new string('a', length) + ", anyOf: [" + alternatives + "] }";
        SetActionFields("requirements: [" + string.Join(", ", Enumerable.Repeat(group, groups)) + "]");
        if (valid)
            Assert.That(ReadSwitch(_root).Requirements, Has.Count.EqualTo(groups));
        else
            Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_root).LoadRooms());
    }

    [TestCase("grantDiscovery: sign")]
    [TestCase("requirements: [{ hint: Prüfen, anyOf: [{ room: next, object: gate, state: open }] }]")]
    public void LegacyActionsKeepDirectEffectsAndNewFieldsRequireUpgrade(string fields)
    {
        var legacy = ReadSwitch(Fixture);
        Assert.That(legacy.Requirements, Is.Null);
        Assert.That(legacy.GrantDiscovery, Is.Null);
        Assert.That(legacy.Effects!.Single().State, Is.EqualTo("open"));
        Replace("world.yaml", "1.20.0", "1.19.0");
        Replace("rooms/next.yaml", "grantDiscovery: gate-opened,", "");
        Assert.That(ReadSwitch(_root).Requirements, Is.Null);
        SetActionFields(fields);
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_root).LoadRooms());
    }

    private static ObjectAction ReadSwitch(string root) => WorldPackage.Load(root).LoadRooms()
        .Single(room => room.Id == "hall").Objects!.Single(obj => obj.Id == "switch")
        .Interaction!.Actions.Single(action => action.Id == "switch-on");

    private void SetActionFields(string fields) =>
        Replace("rooms/hall.yaml", "name: Einschalten", "name: Einschalten\n          " + fields);

    private void Replace(string file, string before, string after)
    {
        var path = Path.Combine(_root, file);
        File.WriteAllText(path, File.ReadAllText(path).Replace(before, after, StringComparison.Ordinal));
    }
}
