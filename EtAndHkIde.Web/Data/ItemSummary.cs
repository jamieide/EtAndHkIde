using EtAndHkIde.Archive.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;

namespace EtAndHkIde.Web.Data
{
    public class ItemSummary
    {
        public string Key { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Abstract { get; set; } = string.Empty;
        public string Creators { get; set; } = string.Empty;
        public ItemContentType ItemContentType { get; set; } = ItemContentType.Undefined;
        public DateOnly? Date { get; set; } = null;

        public bool HasTranscript { get; set; }

        public string Image { get; set; } = string.Empty;
        public string ImageThumbnail { get; set; } = string.Empty;
        public bool HasImage => !string.IsNullOrEmpty(Image);

        public IDictionary<string, string> Attributes { get; set; } = new Dictionary<string, string>();


        // TODO this is geared towards newspaper articles only
        public string Source(string delimiter = " &bull; ")
        {
            string getAttribute(string key) => Attributes.TryGetValue(key, out var value) ? value : "";

            var parts = new[]
            {
                getAttribute("Publication"),
                Date.HasValue ? Date.Value.ToString("MMMM d, yyyy") : getAttribute("Date")
            }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(HtmlEncoder.Default.Encode);
            return string.Join(delimiter, parts);
        }
    }
}
