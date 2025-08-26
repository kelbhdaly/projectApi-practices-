using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wep.API.Data.Models;
using Wep.API.DTOs;
using Wep.API.Services.ServiceAbstract;

namespace Wep.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class itemController(IItemService _itemService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> GetAllItems()
        {
            var items =await _itemService.GetAllItemsAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetItemById(int id)
        {
            var item =await _itemService.GetItemByIdAsync(id);
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<Item>> AddItem(ItemDTOs itemDTOs )
        {
            var item =await _itemService.AddItemAsync(itemDTOs);
            return Ok(item);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Item>> UpdateItem(ItemDTOs itemDTOs, int id)
        {
            var item = await _itemService.UpdateItemAsync(itemDTOs, id);
            return Ok(item);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteItem(int id)
        {
            var result = await _itemService.DeleteItemAsync(id);
            return Ok(result);
        }
    }
}
