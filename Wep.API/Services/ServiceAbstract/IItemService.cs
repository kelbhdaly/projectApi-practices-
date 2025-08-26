using Wep.API.Data.Models;
using Wep.API.DTOs;

namespace Wep.API.Services.ServiceAbstract
{
    public interface IItemService
    {
        Task<IEnumerable<Item>> GetAllItemsAsync();
        Task<Item?> GetItemByIdAsync(int id);
        Task<Item> AddItemAsync(ItemDTOs itemDTOs );
        Task<Item> UpdateItemAsync(ItemDTOs itemDTOs, int id);
        Task<bool> DeleteItemAsync(int id);
    }
}
