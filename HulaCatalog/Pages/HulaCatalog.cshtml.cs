using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HulaCatalog.Pages
{
    public class HulaCatalogModel : PageModel
    {
        public List<HulaSong> Hulas { get; private set; } = new();

        public void OnGet()
        {
            Hulas = HulaCatalogStore.Hulas
                .OrderBy(h => h.Title)
                .ToList();
        }
    }
}