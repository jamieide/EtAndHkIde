using System.Collections.Generic;
using System.Linq;

namespace EtAndHkIde.Web.Data
{
    // TODO rename
    public class CollectionSummary
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public int ItemCount { get; set; }

        public CollectionSummary Parent { get; set; } = null;
        public List<CollectionSummary> Children { get; set; } = [];

        public bool HasChildren => Children.Any();
        public int TotaltemCount { get; set; }

        public override string ToString() => $"{Key} {Name} {ItemCount}";
    }
}
