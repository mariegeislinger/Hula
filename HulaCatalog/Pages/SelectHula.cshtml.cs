using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HulaCatalog.Pages
{
    public class SelectHulaModel : PageModel
    {
        // Selected Hula ID from dropdown
        [BindProperty]
        public int? SelectedHulaId { get; set; }

        // Dropdown items
        public List<SelectListItem> HulaList { get; private set; } = new();

        // Selected Hula details
        public HulaSong? SelectedHula { get; private set; }

        public void OnGet()
        {
            LoadDropdown();
        }

        public void OnPost()
        {
            LoadDropdown();

            if (SelectedHulaId.HasValue)
            {
                SelectedHula = HulaCatalogStore.Hulas
                    .FirstOrDefault(h => h.Id == SelectedHulaId.Value);
            }
        }

        private void LoadDropdown()
        {
            HulaList = HulaCatalogStore.Hulas
                .OrderBy(h => h.Title)
                .Select(h => new SelectListItem
                {
                    Value = h.Id.ToString(),
                    Text = h.Title ?? "(Untitled)"
                })
                .ToList();
        }
    }
}
