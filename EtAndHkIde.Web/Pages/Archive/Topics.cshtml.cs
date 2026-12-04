using EtAndHkIde.Archive.Models;
using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class TopicsModel(ArchiveViewModel archive, ArchiveService archiveService) : PageModel
    {
        private readonly ArchiveViewModel _archive = archive;
        private readonly ArchiveService _archiveService = archiveService;

        public async Task<ActionResult> OnGet(string key)
        {
            throw new NotImplementedException();
            Items = await _archiveService.GetItemsByCollection(key);
            return Page();
        }

        public CollectionSummaryViewModel Topic { get; set; }
        public List<Item> Items { get; set; }

    }
}
