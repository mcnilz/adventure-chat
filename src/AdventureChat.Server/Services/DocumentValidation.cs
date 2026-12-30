using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

internal static class DocumentValidation
{
    public static void Validate(RoomYamlDto room, bool supported, List<string> errors)
    {
        foreach (var detail in room.Details ?? [])
            Check(detail.Name, detail.Document);
        foreach (var obj in room.Objects ?? [])
        foreach (var state in obj.Interaction?.States ?? [])
            if (state.InventoryItem is { } item) Check(item.Id, item.Document);

        void Check(string source, ReadableDocument? document)
        {
            if (document is null) return;
            if (!supported)
            {
                errors.Add($"{source}: document requires format 1.21.0.");
                return;
            }
            if (document.Pages is not { Count: >= 1 and <= 16 } pages)
            {
                errors.Add($"{source}: document.pages requires 1–16 pages.");
                return;
            }
            for (var index = 0; index < pages.Count; index++)
            {
                var page = pages[index];
                if (page is null || page.Text is null && page.Image is null ||
                    page.Text is { } text && (string.IsNullOrWhiteSpace(text) || text.Length > 4000) ||
                    page.Image is { } image && string.IsNullOrWhiteSpace(image))
                    errors.Add($"{source}: document.pages[{index}] requires text (1–4000 characters), an image or both.");
            }
        }
    }
}
