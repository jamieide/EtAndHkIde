using EtAndHkIde.Archive.Models;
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
            CollectionSummary = _archiveCatalog.GetByKey(collectionKey);
            if (CollectionSummary == null)
            {
                return NotFound();
            }
            Breadcrumbs = _archiveCatalog.GetPathByKey(collectionKey);
            Items = await _archiveService.GetItemsByCollection(collectionKey);
            return Page();
        }

        public CollectionSummary CollectionSummary { get; set; }
        public IEnumerable<Item> Items { get; set; }
        public IEnumerable<CollectionSummary> Breadcrumbs { get; set; }
        
    }
}
