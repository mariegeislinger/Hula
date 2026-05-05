namespace HulaCatalog.Pages
{
    /// <summary>
    /// Shared in-memory store for the Hula application.
    /// This is the single source of truth for:
    ///  - The Hula catalog
    ///  - The Performance set list
    /// </summary>
    public static class HulaCatalogStore
    {
        /// <summary>
        /// Full catalog of Hulas
        /// </summary>
        public static List<HulaSong> Hulas { get; } = new()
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
                Description = "A chant requesting knowledge and inspiration."
            },
            new HulaSong
            {
                Id = 3,
                Title = "Hanohano Hanalei",
                TitleTranslation = "Honored and Glorious Hanalei",
                Type = "Mele",
                HulaStyle = "ʻAuana",
                Description = "A mele praising the beauty and rain of Hanalei."
            }
        };

        /// <summary>
        /// Selected Hula IDs for the Performance Set List
        /// </summary>
        public static List<int> PerformanceSetList { get; } = new();

        /// <summary>
        /// Returns the next available Hula ID
        /// </summary>
        public static int NextId()
        {
            return Hulas.Count == 0
                ? 1
                : Hulas.Max(h => h.Id) + 1;
        }
    }

    /// <summary>
    /// Model representing a single Hula in the catalog
    /// </summary>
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