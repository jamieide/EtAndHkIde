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
        public string Date { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; }
        public DateTime DateModified { get; set; }
        public ItemContentType ItemContentType { get; set; }
        public string Citation { get; set; } = string.Empty;
        public string PrimaryImage { get; set; } = string.Empty;
        public string PrimaryImageThumbnail { get; set; } = string.Empty;
        public IDictionary<string, string> Attributes { get; set; } = new Dictionary<string, string>();


        // TODO this is geared towards newspaper articles only
        public string Source(string delimiter = "&nbsp;&middot;&nbsp;<wbr>")
        {
            string getAttribute(string key) => Attributes.TryGetValue(key, out var value) ? value : "";

            var date = getAttribute("Date");
            if( DateTime.TryParse(date, out var parsedDate))
            {
                date = parsedDate.ToString("MMMM d, yyyy");
            }

            var parts = new[]
            {
                getAttribute("Publication"),
                getAttribute("Place"),
                date
            }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(HtmlEncoder.Default.Encode);
            return string.Join(delimiter, parts);
        }
    }
}
