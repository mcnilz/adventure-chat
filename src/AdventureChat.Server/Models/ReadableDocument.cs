using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace AdventureChat.Server.Models;

public sealed record ReadableDocument(List<DocumentPage> Pages)
{
    public ReadableDocument() : this(new List<DocumentPage>()) { }
}

public sealed record DocumentPage(
    [property: YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)] string? Text,
    string? Image)
{
    public DocumentPage() : this(null, null) { }
}
