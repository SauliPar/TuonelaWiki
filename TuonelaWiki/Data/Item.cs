using System.ComponentModel.DataAnnotations;

namespace TuonelaWiki.Data
{
    public class Item
    {
        [Key]
        public int ItemId { get; set; } // Explicitly marked as primary key

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}