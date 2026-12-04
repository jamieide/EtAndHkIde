using EtAndHkIde.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace EtAndHkIde.Web.Pages.Archive
{
    public class IndexModel(ArchiveViewModel archive) : PageModel
    {

        public async Task<IActionResult> OnGetAsync()
        {
            return Page();
        }

        public ArchiveViewModel Archive { get; set; } = archive;
    }
}
