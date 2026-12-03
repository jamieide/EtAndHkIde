namespace EtAndHkIde.Web.Data
{
    public class CollectionSummaryViewModel
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public int ItemCount { get; set; }
        public string ParentKey { get; set; }

        public override string ToString() => $"{Key} {Name} {ItemCount}";
    }
}
