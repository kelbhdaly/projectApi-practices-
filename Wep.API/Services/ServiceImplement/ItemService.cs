using Wep.API.Data.Models;
using Wep.API.DTOs;
using Wep.API.Services.ServiceAbstract;
using Wep.API.UnitOfWork;

namespace Wep.API.Services.ServiceImplement
{
    public class ItemService(IUnitOfWork _unitOfWork) : IItemService
    {
        public async Task<Item> AddItemAsync(ItemDTOs itemDTOs)
        {
            using var stream = new MemoryStream();
            await itemDTOs.Image.CopyToAsync(stream);
            var itemRepo = _unitOfWork.GetRepository<Item>();
            try
            {

                var item = new Item
                {
                    Name = itemDTOs.Name,
                    Price = itemDTOs.Price,
                    Notes = itemDTOs.Notes,
                    CategoryId = itemDTOs.CategoryId,
                    Image = stream.ToArray()

                };
                await itemRepo.AddAsync(item);
                await _unitOfWork.SaveAsync();

                return item;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> DeleteItemAsync(int id)
        {
            try
            {

                var itemRepo = _unitOfWork.GetRepository<Item>();
                var item = await itemRepo.GetByIdAsync(id);
                if (item == null)
                {
                    throw new Exception("Item not found");
                }
                itemRepo.Delete(item);
                await _unitOfWork.SaveAsync();
                return true;

            }
            catch (Exception ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
        }

        public async Task<IEnumerable<Item>> GetAllItemsAsync()
        {
            var itemRepo = _unitOfWork.GetRepository<Item>();
            return await itemRepo.GetAllAsync();
        }

        public async Task<Item?> GetItemByIdAsync(int id)
        {
            var itemRepo = _unitOfWork.GetRepository<Item>();
            var item = await itemRepo.GetByIdAsync(id);
            return item ?? null;
        }

    

        public async Task<Item> UpdateItemAsync(ItemDTOs itemDTOs, int id)
        {
            using var stream = new MemoryStream();
            await itemDTOs.Image.CopyToAsync(stream);
            var itemRepo = _unitOfWork.GetRepository<Item>();
            var getItem = await itemRepo.GetByIdAsync(id);
            if (getItem == null)
            {
                throw new KeyNotFoundException("Item not found");
            }
            else
            {
                getItem.Name = itemDTOs.Name;
                getItem.Price = itemDTOs.Price;
                getItem.Notes = itemDTOs.Notes;
                getItem.CategoryId = itemDTOs.CategoryId;
                getItem.Image = stream.ToArray();
                itemRepo.Update(getItem);
                await _unitOfWork.SaveAsync();
                return getItem;
            }
        }
    }
}
