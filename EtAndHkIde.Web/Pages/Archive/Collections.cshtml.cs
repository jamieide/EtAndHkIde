using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class CollectionsModel(ArchiveCatalog archiveCatalog, ArchiveService archiveService) : PageModel
    {
        private readonly ArchiveCatalog _archiveCatalog = archiveCatalog;
        private readonly ArchiveService _archiveService = archiveService;

        public async Task<ActionResult> OnGet(string collectionKey)
        {
            Collection = _archiveCatalog.GetByKey(collectionKey);
            if (Collection == null)
            {
                return NotFound();
            }
            Breadcrumbs = _archiveCatalog.GetPathByKey(collectionKey);
            Items = await _archiveService.GetItemSummariesByCollection(collectionKey);
            return Page();
        }

        public CollectionSummary Collection { get; set; }
        public IEnumerable<ItemSummary> Items { get; set; }
        public IEnumerable<CollectionSummary> Breadcrumbs { get; set; }
        
    }
}
