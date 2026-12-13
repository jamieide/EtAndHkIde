using EtAndHkIde.Archive;
using EtAndHkIde.Archive.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Data
{

    // TODO convert to view models
    public class ArchiveService
    {
        private readonly ArchiveDbContext _dbContext;

        public ArchiveService(ArchiveDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Collection>> GetRootCollections()
        {
            return await _dbContext.Collection
                .Where(x => x.Key == x.ParentKey)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<Collection>> GetSubCollections(string key)
        {
            return await _dbContext.Collection
                .Where(x => x.Key != x.ParentKey && x.ParentKey == key.ToUpperInvariant())
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        [Obsolete]
        public async Task<List<Item>> GetItemsByCollection(string collectionKey)
        {
            return await _dbContext.Item
                .Where(x => x.CollectionItems.Any(y => y.Collection.Key == collectionKey.ToUpperInvariant()))
                .OrderBy(x => x.Date)
                .Include(x => x.Attachments)
                .ToListAsync();
        }

        [Obsolete]
        public async Task<Item> GetItem(string itemKey)
        {
            return await _dbContext.Item
                .Where(x => x.Key == itemKey.ToUpperInvariant())
                .Include(x => x.Attachments)
                .Include(x => x.Attributes)
                .Include(x => x.Notes)
                .SingleOrDefaultAsync();
        }

        [Obsolete]
        public async Task<Item> GetItem(string collectionKey, string itemKey)
        {
            return await _dbContext.Item
                .Where(x => x.Key == itemKey.ToUpperInvariant() &&
                    x.CollectionItems.Any(y => y.Collection.Key == collectionKey.ToUpperInvariant()))
                .Include(x => x.Attachments)
                .Include(x => x.Attributes)
                .Include(x => x.Notes)
                .SingleOrDefaultAsync();
        }

        public async Task<IEnumerable<ItemSummary>> GetItemSummariesByCollection(string collectionKey)
        {
            var items = await _dbContext.Item
                .Where(x => x.CollectionItems.Any(y => y.Collection.Key == collectionKey.ToUpperInvariant()))
                .Include(x => x.Attachments)
                .Include(x => x.Attributes)
                .Include(x => x.Notes)
                .OrderBy(x => x.Date)
                .ToListAsync();

            var itemSummaries = new List<ItemSummary>();
            foreach (var item in items)
            {
                var itemSummary = new ItemSummary
                {
                    Key = item.Key,
                    ItemType = item.ItemType,
                    Title = item.Title,
                    Abstract = item.Abstract,
                    Creators = item.Creators,
                    ItemContentType = item.ItemContentType,
                    Date = item.Date,
                    Attributes = item.Attributes.ToDictionary(k => k.Name, v => v.Value),
                    HasTranscript = item.Notes.Any(y => y.NoteContentType == NoteContentType.Transcript)
                };

                // TODO check for primary image
                var firstImage = item.Attachments
                    .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.Image));
                if (firstImage is not null)
                {
                    itemSummary.ImageThumbnail = firstImage.Thumbnail;
                    itemSummary.Image = firstImage.Image;
                }

                itemSummaries.Add(itemSummary);
            }
            return itemSummaries;
        }

        public async Task<ItemDetails> GetItemDetails(string collectionKey, string itemKey)
        {
            var item = await _dbContext.Item
                .Where(x => x.Key == itemKey.ToUpperInvariant() &&
                    x.CollectionItems.Any(y => y.Collection.Key == collectionKey.ToUpperInvariant()))
                .Include(x => x.Attachments)
                .Include(x => x.Attributes)
                .Include(x => x.CollectionItems).ThenInclude(y => y.Collection)
                .Include(x => x.Notes)
                .SingleOrDefaultAsync();
            if (item == null)
            {
                return null;
            }
            var itemDetails = new ItemDetails
            {
                Key = item.Key,
                ItemType = item.ItemType,
                Title = item.Title,
                Abstract = item.Abstract,
                Creators = item.Creators,
                Date = item.Date,
                ItemContentType = item.ItemContentType
            };

            // TODO populate on DB load
            var firstImage = item.Attachments
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.Image));
            if (firstImage is not null)
            {
                itemDetails.ImageThumbnail = firstImage.Thumbnail;
                itemDetails.Image = firstImage.Image;
            }
            itemDetails.Attributes = item.Attributes
                .ToDictionary(k => k.Name, v => v.Value);
            itemDetails.Collections = item.CollectionItems
                .ToDictionary(k => k.Collection.Key, v => v.Collection.Name);
            itemDetails.Attachments = item.Attachments.Select(x => new AttachmentSummary
            {
                LinkMode = x.LinkMode,
                ContentType = x.ContentType,
                Caption = x.Caption,
                Image = x.Image,
                Thumbnail = x.Thumbnail
            }).ToArray();
            // TODO I now have note content type to care about, use view models
            itemDetails.Notes = item.Notes
                .ToDictionary(k => k.Key, v => v.Content);

            return itemDetails;
        }

        // TODO make async
        public List<CollectionSummaryDTO> GetCollectionSummaryDTOs()
        {
            return _dbContext.Collection
                .Select(x => new CollectionSummaryDTO
                {
                    Key = x.Key,
                    Name = x.Name,
                    ParentKey = x.ParentKey,
                    ItemCount = x.CollectionItems.Count()
                }).ToList();
        }

    }
}
