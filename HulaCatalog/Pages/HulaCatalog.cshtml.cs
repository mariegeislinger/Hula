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
                Name = "HeneHene ko Aka",
                Description = "Joride on a trolley",
                ImageFileName = "Henehene.jpg"
            },
            new Hula
            {
                Id = 2,
                Name = "E Ho Mai",
                Description = "Oli to our ancestor to grant us wisdom ",
                ImageFileName = "Ehomai.jpg"
            },
    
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