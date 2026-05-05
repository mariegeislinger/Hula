using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HulaCatalog.Pages
{
    public class PerformanceModel : PageModel
    {
        [BindProperty]
        public int? SelectedHulaId { get; set; }

        public SelectList CatalogOptions { get; private set; }
            = new SelectList(Enumerable.Empty<HulaSong>(), "Id", "Title");

        public List<HulaSong> SetList { get; private set; } = new();

        public void OnGet()
        {
            Load();
        }

        public IActionResult OnPostAdd()
        {
            if (SelectedHulaId.HasValue)
            {
                int id = SelectedHulaId.Value;

                bool exists = HulaCatalogStore.Hulas.Any(h => h.Id == id);
                bool alreadyAdded = HulaCatalogStore.PerformanceSetList.Contains(id);

                if (exists && !alreadyAdded)
                {
                    HulaCatalogStore.PerformanceSetList.Add(id);
                }
            }

            return RedirectToPage();
        }

        public IActionResult OnPostRemove(int id)
        {
            HulaCatalogStore.PerformanceSetList.Remove(id);
            return RedirectToPage();
        }

        private void Load()
        {
            CatalogOptions = new SelectList(
                HulaCatalogStore.Hulas.OrderBy(h => h.Title),
                "Id",
                "Title"
            );

            SetList = HulaCatalogStore.Hulas
                .Where(h => HulaCatalogStore.PerformanceSetList.Contains(h.Id))
                .ToList();
        }
    }
}
