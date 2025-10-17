using System.ComponentModel.DataAnnotations;

namespace TuonelaWiki.Data
{
    public class Region
    {
        [Key]
        public string RegionName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}