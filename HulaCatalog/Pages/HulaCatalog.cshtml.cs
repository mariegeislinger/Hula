using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HulaCatalog.Pages
{
    public class HulaModel : PageModel
    {
        [BindProperty]
        public int? SelectedHulaId { get; set; }

        public SelectList HulaList { get; set; }

        public Hula SelectedHula { get; set; }

        private static readonly List<Hula> Hulas = new()
        {
            new Hula
            {
                Id = 1,
                Name = "Classic Hula",
                Description = "A traditional hula hoop for everyday spinning.",
                Price = 19.99m,
                ImageFileName = "classic-hula.jpg"
            },
            new Hula
            {
                Id = 2,
                Name = "Weighted Hula",
                Description = "Heavier hoop for fitness and core strength.",
                Price = 29.99m,
                ImageFileName = "weighted-hula.jpg"
            },
            new Hula
            {
                Id = 3,
                Name = "LED Hula",
                Description = "Light-up hula hoop for nighttime fun.",
                Price = 39.99m,
                ImageFileName = "led-hula.jpg"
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
            HulaList = new SelectList(Hulas, "Id", "Name");
        }
    }

    public class Hula
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageFileName { get; set; }
    }
}