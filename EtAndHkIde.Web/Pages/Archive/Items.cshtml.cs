using EtAndHkIde.Archive.Models;
using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class ItemModel(ArchiveCatalog archiveCatalog, ArchiveService archiveService) : PageModel
    {
        private readonly ArchiveCatalog _archiveCatalog = archiveCatalog;
        private readonly ArchiveService _archiveService = archiveService;

        public async Task<IActionResult> OnGet(string collectionKey, string itemKey)
        {
            Collection = _archiveCatalog.GetByKey(collectionKey);
            if (Collection == null)
            {
                return NotFound();
            }
            Breadcrumbs = _archiveCatalog.GetPathByKey(collectionKey);
            Item = await _archiveService.GetItemDetails(collectionKey, itemKey);
            if (Item == null)
            {
                return NotFound();
            }
            return Page();
        }

        public CollectionSummary Collection { get; set; }
        public ItemDetails Item { get; set; }
        public IEnumerable<CollectionSummary> Breadcrumbs { get; set; }
    }
}
