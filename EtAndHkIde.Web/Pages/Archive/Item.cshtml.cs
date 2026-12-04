using EtAndHkIde.Archive.Models;
using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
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
            return Page();
        }

        public Item Item { get; set; }
    }
}
