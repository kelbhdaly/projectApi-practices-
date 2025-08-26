using System.ComponentModel.DataAnnotations;

namespace Wep.API.Data.Models
{
    public class Category
    {
        
        public int Id { get; set; }
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; } = default!;
        public string? Notes { get; set; }
        public List<Item> Items { get; set; }
    }
}
