using EtAndHkIde.Archive.Models;
using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class CollectionsModel(ArchiveViewModel archive, ArchiveService archiveService) : PageModel
    {
        private readonly ArchiveViewModel _archive = archive;
        private readonly ArchiveService _archiveService = archiveService;

        public async Task<ActionResult> OnGet(string key)
        {
            Collection = _archive.GroupsByKey[key];
            Items = await _archiveService.GetItemsByCollection(key);
            return Page();
        }

        public CollectionSummaryViewModel Collection { get; set; }
        public List<Item> Items { get; set; }
    }
}
