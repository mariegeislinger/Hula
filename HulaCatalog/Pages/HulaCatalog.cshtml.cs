using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HulaCatalog.Pages
{
    public class HulaModel : PageModel
    {
        [BindProperty]
        public int? SelectedHulaId { get; set; }

        public SelectList? HulaList { get; set; }

        public HulaSong? SelectedHula { get; set; }

        private static readonly List<HulaSong> Hulas = new()
        {
            new HulaSong
            {
                Id = 1,
                Title = "Henehene Ko Aka",
                TitleTranslation = "Playful Laughter of the Shadow",
                Type = "Mele",
                HulaStyle = "ʻAuana",
                Description = "A lighthearted mele often performed with playful movement."
            },
            new HulaSong
            {
                Id = 2,
                Title = "E Ho Mai",
                TitleTranslation = "Grant / Bestow",
                Type = "Mele Hoʻāla",
                HulaStyle = "Kahiko",
                Description = "A chant requesting knowledge, inspiration, and permission."
            },
            new HulaSong
            {
                Id = 3,
                Title = "Hanohano Hanalei",
                TitleTranslation = "Honored and Glorious Hanalei",
                Type = "Mele",
                HulaStyle = "ʻAuana",
                Description = "A mele praising the beauty and rain of Hanalei."
            },
            new HulaSong
            {
                Id = 4,
                Title = "Kamaliʻi O Ka Pō",
                TitleTranslation = "Children of the Night",
                Type = "Mele",
                HulaStyle = "ʻAuana",
                Description = "A gentle mele commonly used for children or beginners."
            }
        };

        public void OnGet()
        {
            LoadHulaList();
        }

        public void OnPost()
        {
            LoadHulaList();

            if (SelectedHulaId.HasValue)
            {
                SelectedHula = Hulas
                    .FirstOrDefault(h => h.Id == SelectedHulaId.Value);
            }
        }

        private void LoadHulaList()
        {
            HulaList = new SelectList(Hulas, "Id", "Title");
        }
    }

    public class HulaSong
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? TitleTranslation { get; set; }
        public string? Type { get; set; }
        public string? HulaStyle { get; set; }
        public string? Description { get; set; }
    }
}