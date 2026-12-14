using EtAndHkIde.CLI.OpenAI;
using HtmlAgilityPack;

namespace EtAndHkIde.CLI.Zotero
{
    /// <summary>
    /// Convert notes in "Clippings" items to items
    /// </summary>
    /// <param name="zotero"></param>
    /// <param name="openAi"></param>
    internal class ClippingConverter(ZoteroLocalApiService zotero, OpenAIService openAi)
    {
        private readonly ZoteroLocalApiService _zotero = zotero;
        private readonly OpenAIService _openAi = openAi;

        public async Task ExecuteAsync(string collectionKey)
        {
            var items = await _zotero.GetItemsByCollectionAsync(collectionKey);
            items = items
                .Where(x => x.Data.TryGetValue("title", out var el) && el.GetString() == "Clippings")
                .ToList();

            foreach (var item in items)
            {
                string publicationTitle = string.Empty;
                string place = string.Empty;
                if(item.Data.TryGetValue("publicationTitle", out var el1))
                {
                    publicationTitle = el1.GetString() ?? string.Empty;
                }
                if(item.Data.TryGetValue("place", out var el2))
                {
                    place = el2.GetString() ?? string.Empty;
                }

                var children = await _zotero.GetChildrenByItemAsync(item.Key);
                children = children
                    .Where(x => x.Data.TryGetValue("itemType", out var el) && el.GetString() == "note")
                    .ToList();
                foreach(var child in children)
                {
                    var content = child.Data["note"].GetString();
                    
                    var doc = new HtmlDocument();
                    doc.LoadHtml(content);
                    var paragraphs = doc.DocumentNode.SelectNodes("//p");
                    string? date = paragraphs?.FirstOrDefault()?.InnerText.Trim() ?? string.Empty;
                    var contentParagraphs = paragraphs?
                        .Skip(1)
                        .Select(p => HtmlEntity.DeEntitize(p.InnerText.Trim())) ?? [];
                    if (string.IsNullOrWhiteSpace(date) || !contentParagraphs.Any())
                    {
                        Console.WriteLine($"Skipping note '{child.Key}'.");
                        continue;
                    }

                    string noteContent = string.Join("\n", contentParagraphs);

                    var title = await _openAi.GenerateTitleAsync(noteContent);
                    await _zotero.CreateClippingItem(title, publicationTitle, place, date, noteContent, collectionKey);
                }
            }
        }
    }
}
