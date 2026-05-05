using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HulaCatalog.Pages
{
    public class AddHulaModel : PageModel
    {
        [BindProperty]
        public NewHulaInput NewHula { get; set; } = new();

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            HulaCatalogStore.Hulas.Add(new HulaSong
            {
                Id = HulaCatalogStore.NextId(),
                Title = NewHula.Title,
                TitleTranslation = NewHula.TitleTranslation,
                Type = NewHula.Type,
                HulaStyle = NewHula.HulaStyle,
                Description = NewHula.Description
            });

            return RedirectToPage("/HulaCatalog");
        }
    }

    public class NewHulaInput
    {
        public string Title { get; set; } = string.Empty;
        public string? TitleTranslation { get; set; }
        public string? Type { get; set; }
        public string? HulaStyle { get; set; }
        public string? Description { get; set; }
    }
}