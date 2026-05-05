using System.ComponentModel.DataAnnotations;

namespace HulaCatalog.Pages
{
    // Shared in-memory store: Catalog list + one performance set list
    public static class HulaCatalogStore
    {
        // Single source of truth for your catalog
        public static List<HulaSong> HulaList { get; } = new()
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

        // The performance set list stores IDs from HulaList
        public static List<int> PerformanceSetListIds { get; } = new();

        public static int NextHulaId()
        {
            return HulaList.Count == 0 ? 1 : HulaList.Max(h => h.Id) + 1;
        }
    }

    // Your catalog item model
    public class HulaSong
    {
        public int Id { get; set; }

        public string? Title { get; set; }
        public string? TitleTranslation { get; set; }
        public string? Type { get; set; }
        public string? HulaStyle { get; set; }
        public string? Description { get; set; }
    }

    // Input model for adding new catalog items (keeps binding/validation clean)
    public class NewHulaInput
    {
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        public string TitleTranslation { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string HulaStyle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
