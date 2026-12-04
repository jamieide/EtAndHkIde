using System.Collections.Generic;
using System.Linq;

namespace EtAndHkIde.Web.Data
{
    public class CollectionSummaryViewModel
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public GroupType GroupType { get; set; }
        public int ItemCount { get; set; }

        public CollectionSummaryViewModel Parent { get; set; } = null;
        public List<CollectionSummaryViewModel> Children { get; set; } = [];

        public bool HasChildren => Children.Any();
        public int TotaltemCount { get; set; }

        public override string ToString() => $"{Key} {Name} {ItemCount}";
    }

    public enum GroupType
    {
        Collection,
        Topic
    }
}
