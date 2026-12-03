using EtAndHkIde.Web.Data;
using EtAndHkIde.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class IndexModel(AppSettings appSettings) : PageModel
    {
        private readonly AppSettings _appSettings = appSettings;

        public async Task<IActionResult> OnGetAsync()
        {
            Collections = _appSettings.Archive.Root.Children
                .Select(x => x.Collection)
                .ToList();
            return Page();
        }

        public List<CollectionSummaryViewModel> Collections { get; set; }
    }
}
