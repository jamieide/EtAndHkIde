using System.ComponentModel.DataAnnotations;

namespace EtAndHkIde.Archive.Models
{
    public class Item
    {
        [Key]
        public long Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Abstract { get; set; } = string.Empty;
        public string Creators { get; set; } = string.Empty;
        [Obsolete("Retrieve from attributes")]
        public string Date { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; }
        public DateTime DateModified { get; set; }
        public ItemContentType ItemContentType { get; set; }
        [Obsolete]
        public string Citation { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;

        public ICollection<CollectionItem> CollectionItems { get; set; } = [];
        public ICollection<Attachment> Attachments { get; set; } = [];
        public ICollection<ItemAttribute> Attributes { get; set; } = [];
        public ICollection<Note> Notes { get; set; } = [];

        public override string ToString() => $"{Key} {Title}";
    }
}
