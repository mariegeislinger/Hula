using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HulaCatalog.Pages
{
    public class HulaListModel : PageModel
    {
        // Display list (always non-null)
        public List<HulaSong> Hulas { get; private set; } = new();

        // Bound form input for adding
        [BindProperty]
        public NewHulaInput NewHula { get; set; } = new();

        public void OnGet()
        {
            Load();
        }

        public IActionResult OnPostAdd()
        {
            if (!ModelState.IsValid)
            {
                Load();
                return Page();
            }

            var song = new HulaSong
            {
                Id = HulaCatalogStore.NextHulaId(),
                Title = NewHula.Title,
                TitleTranslation = string.IsNullOrWhiteSpace(NewHula.TitleTranslation) ? null : NewHula.TitleTranslation,
                Type = string.IsNullOrWhiteSpace(NewHula.Type) ? null : NewHula.Type,
                HulaStyle = string.IsNullOrWhiteSpace(NewHula.HulaStyle) ? null : NewHula.HulaStyle,
                Description = string.IsNullOrWhiteSpace(NewHula.Description) ? null : NewHula.Description
            };

            HulaCatalogStore.HulaList.Add(song);

            return RedirectToPage();
        }

        // Optional: delete from catalog (also removes from performance set list)
        public IActionResult OnPostDelete(int id)
        {
            var removed = HulaCatalogStore.HulaList.RemoveAll(h => h.Id == id);
            if (removed > 0)
            {
                HulaCatalogStore.PerformanceSetListIds.RemoveAll(x => x == id);
            }

            return RedirectToPage();
        }

        private void Load()
        {
            Hulas = HulaCatalogStore.HulaList
                .OrderBy(h => h.Title)
                .ToList();
        }
    }
}