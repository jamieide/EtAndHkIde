using EtAndHkIde.Archive.Utilities;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class CollectionTrees
    {
        public CollectionTrees(CollectionTree archive, CollectionTree topical)
        {
            Archive = archive;
            Topical = topical;
        }

        public CollectionTree Archive { get; }
        public CollectionTree Topical { get; }
    }
}
