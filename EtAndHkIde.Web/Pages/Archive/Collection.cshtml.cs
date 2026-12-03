using EtAndHkIde.Archive.Models;
using EtAndHkIde.Web.Data;
using EtAndHkIde.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class CollectionModel(ArchiveService archiveService, AppSettings appSettings) : PageModel
    {
        private readonly ArchiveService _archiveService = archiveService;
        private readonly AppSettings _appSettings = appSettings;

        public async Task<IActionResult> OnGet(string key)
        {
            //Collection = _collectionTree.Get(key).Collection;
            //SubCollections = _collectionTree.Get(key).Children
            //    .Select(x => x.Collection)
            //    .ToList();
            //Items = await _archiveService.GetItemsByCollection(key);
            //return Page();
            return NotFound();
        }

        public Collection Collection { get; set; }
        public List<Collection> SubCollections { get; set; }
        public List<Item> Items { get; set; }
    }
}
