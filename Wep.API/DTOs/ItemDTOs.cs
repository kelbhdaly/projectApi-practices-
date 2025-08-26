using System.ComponentModel.DataAnnotations.Schema;
using Wep.API.Data.Models;

namespace Wep.API.DTOs
{
    public class ItemDTOs
    {
        public string Name { get; set; } = default!;
        public double Price { get; set; }
        public string? Notes { get; set; }
        public IFormFile Image { get; set; }
        public int CategoryId { get; set; }
    }
}
