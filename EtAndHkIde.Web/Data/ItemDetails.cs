using System.Collections.Generic;

namespace EtAndHkIde.Web.Data
{
    public class ItemDetails : ItemSummary
    {
        public IDictionary<string, string> Collections { get; set; }
        public IEnumerable<AttachmentSummary> Attachments { get; set; }
        public IDictionary<string, string> Notes { get; set; }
    }
}
