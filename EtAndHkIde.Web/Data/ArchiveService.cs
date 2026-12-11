using EtAndHkIde.Archive;
using EtAndHkIde.Archive.Models;
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Item>> GetItemsByCollection(string collectionKey)
        {
            return await _dbContext.Item
                .Where(x => x.CollectionItems.Any(y => y.Collection.Key == collectionKey.ToUpperInvariant()))
                .OrderBy(x => x.Date)
                .Include(x => x.Attachments)
                .ToListAsync();
        }

        public async Task<Item> GetItem(string itemKey)
        {
            return await _dbContext.Item
                .Where(x => x.Key == itemKey.ToUpperInvariant())
                .Include(x => x.Attachments)
                .Include(x => x.Attributes)
                .Include(x => x.Notes)
                .SingleOrDefaultAsync();
        }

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

        public async Task<List<string>> GetCollectionMembershipByItem(string itemKey)
        {
            return await _dbContext.CollectionItem
                .Where(x => x.Item.Key == itemKey.ToUpperInvariant())
                .Select(x => x.Collection.Key)
                .ToListAsync();
        }
    }
}
