using EtAndHkIde.Archive.Models;
using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class BrowseModel(ArchiveViewModel archive, ArchiveService archiveService) : PageModel
    {
        private readonly ArchiveViewModel _archive = archive;
        private readonly ArchiveService _archiveService = archiveService;

        public async Task<ActionResult> OnGet(string key)
        {
            if (!_archive.GroupsByKey.TryGetValue(key, out var group))
            {
                return NotFound();
            }

            Group = group;
            Items = await _archiveService.GetItemsByCollection(key);
            Breadcrumbs = _archive.PathsByKey[key];
            return Page();
        }

        public CollectionSummaryViewModel Group { get; set; }
        public List<Item> Items { get; set; }
        public List<CollectionSummaryViewModel> Breadcrumbs { get; set; }
    }
}
