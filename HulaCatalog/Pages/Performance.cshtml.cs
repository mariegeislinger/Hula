using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HulaCatalog.Pages
{
    public class PerformanceModel : PageModel
    {
        // Dropdown selection (one at a time)
        [BindProperty]
        public int? SelectedHulaIdToAdd { get; set; }

        // Dropdown source
        public SelectList CatalogOptions { get; private set; }
            = new SelectList(Enumerable.Empty<HulaSong>(), "Id", "Title");

        // Selected set list as full objects (always non-null)
        public List<HulaSong> SetList { get; private set; } = new();

        public void OnGet()
        {
            Load();
        }

        public IActionResult OnPostAdd()
        {
            if (SelectedHulaIdToAdd.HasValue)
            {
                var id = SelectedHulaIdToAdd.Value;

                var existsInCatalog = HulaCatalogStore.HulaList.Any(h => h.Id == id);
                var alreadySelected = HulaCatalogStore.PerformanceSetListIds.Contains(id);

                if (existsInCatalog && !alreadySelected)
                {
                    HulaCatalogStore.PerformanceSetListIds.Add(id);
                }
            }

            return RedirectToPage();
        }

        public IActionResult OnPostRemove(int id)
        {
            HulaCatalogStore.PerformanceSetListIds.Remove(id);
            return RedirectToPage();
        }

        public IActionResult OnPostClear()
        {
            HulaCatalogStore.PerformanceSetListIds.Clear();
            return RedirectToPage();
        }

        private void Load()
        {
            CatalogOptions = new SelectList(
                HulaCatalogStore.HulaList.OrderBy(h => h.Title),
                "Id",
                "Title"
            );

            SetList = HulaCatalogStore.HulaList
                .Where(h => HulaCatalogStore.PerformanceSetListIds.Contains(h.Id))
                .OrderBy(h => HulaCatalogStore.PerformanceSetListIds.IndexOf(h.Id)) // keep selection order
                .ToList();
        }
    }
}