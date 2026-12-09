using EtAndHkIde.Archive.Models;
using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class GalleriesModel(ArchiveCatalog archiveCatalog, ArchiveService archiveService) : PageModel
    {
        private readonly ArchiveCatalog _archiveCatalog = archiveCatalog;
        private readonly ArchiveService _archiveService = archiveService;

        public async Task<ActionResult> OnGet(string collectionKey, string itemKey)
        {
            CollectionSummary = _archiveCatalog.GetByKey(collectionKey);
            if (CollectionSummary == null)
            {
                return NotFound();
            }
            Breadcrumbs = _archiveCatalog.GetPathByKey(collectionKey);
            Item = await _archiveService.GetItem(collectionKey, itemKey);
            if (Item == null || Item.ItemContentType != ItemContentType.Gallery)
            {
                return NotFound();
            }
            return Page();
        }

        public CollectionSummary CollectionSummary { get; set; }
        public Item Item { get; set; }
        public IEnumerable<CollectionSummary> Breadcrumbs { get; set; }

    }
}
