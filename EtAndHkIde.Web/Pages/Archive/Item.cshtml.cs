using EtAndHkIde.Archive.Models;
using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class ItemModel(ArchiveViewModel archive, ArchiveService archiveService) : PageModel
    {
        private readonly ArchiveViewModel _archive = archive;
        private readonly ArchiveService _archiveService = archiveService;

        public async Task<IActionResult> OnGet(string groupKey, string key)
        {
            Item = await _archiveService.GetItem(groupKey, key);
            if (Item == null)
            {
                return NotFound();
            }
            Breadcrumbs = _archive.PathsByKey[groupKey];

            var groupKeys = await _archiveService.GetCollectionKeysForItem(key);
            GroupPaths = groupKeys
                .Select(x => _archive.PathsByKey[x])
                .ToList();

            return Page();
        }

        public List<CollectionSummaryViewModel> Breadcrumbs { get; set; }
        public List<List<CollectionSummaryViewModel>> GroupPaths { get; set; }
        public Item Item { get; set; }
    }
}
