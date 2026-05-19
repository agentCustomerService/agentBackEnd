using agentCS.Application.DTOs;
using agentCS.Domain.Entities;
using agentCS.Domain.Interfaces;
using AutoMapper;

namespace agentCS.Application.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;

        public MenuItemService(
            IMenuItemRepository menuItemRepository,
            IRestaurantRepository restaurantRepository,
            IMapper mapper)
        {
            _menuItemRepository = menuItemRepository;
            _restaurantRepository = restaurantRepository;
            _mapper = mapper;
        }

        public async Task<(bool Success, string Message, MenuItemDto? Data)> CreateMenuItemAsync(
            int restaurantId, string ownerId, CreateMenuItemRequest request)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
            if (restaurant == null)
                return (false, "Restaurant not found", null);

            if (restaurant.OwnerId != ownerId)
                return (false, "Unauthorized: You can only add items to your own restaurant", null);

            var menuItem = _mapper.Map<MenuItem>(request);
            menuItem.RestaurantId = restaurantId;

            var createdItem = await _menuItemRepository.AddAsync(menuItem);
            var menuItemDto = _mapper.Map<MenuItemDto>(createdItem);

            return (true, "Menu item created successfully", menuItemDto);
        }

        public async Task<(bool Success, string Message, MenuItemDto? Data)> UpdateMenuItemAsync(
            int menuItemId, string ownerId, UpdateMenuItemRequest request)
        {
            var menuItem = await _menuItemRepository.GetByIdAsync(menuItemId);
            if (menuItem == null)
                return (false, "Menu item not found", null);

            var restaurant = await _restaurantRepository.GetByIdAsync(menuItem.RestaurantId);
            if (restaurant == null || restaurant.OwnerId != ownerId)
                return (false, "Unauthorized: You can only update items in your own restaurant", null);

            _mapper.Map(request, menuItem);
            menuItem.UpdatedAt = DateTime.UtcNow;

            await _menuItemRepository.UpdateAsync(menuItem);
            var menuItemDto = _mapper.Map<MenuItemDto>(menuItem);

            return (true, "Menu item updated successfully", menuItemDto);
        }

        public async Task<(bool Success, string Message)> DeleteMenuItemAsync(
            int menuItemId, string ownerId)
        {
            var menuItem = await _menuItemRepository.GetByIdAsync(menuItemId);
            if (menuItem == null)
                return (false, "Menu item not found");

            var restaurant = await _restaurantRepository.GetByIdAsync(menuItem.RestaurantId);
            if (restaurant == null || restaurant.OwnerId != ownerId)
                return (false, "Unauthorized: You can only delete items from your own restaurant");

            await _menuItemRepository.DeleteAsync(menuItem);

            return (true, "Menu item deleted successfully");
        }

        public async Task<(bool Success, string Message)> UpdateAvailabilityAsync(
            int menuItemId, string ownerId, bool isAvailable)
        {
            var menuItem = await _menuItemRepository.GetByIdAsync(menuItemId);
            if (menuItem == null)
                return (false, "Menu item not found");

            var restaurant = await _restaurantRepository.GetByIdAsync(menuItem.RestaurantId);
            if (restaurant == null || restaurant.OwnerId != ownerId)
                return (false, "Unauthorized: You can only update items in your own restaurant");

            menuItem.IsAvailable = isAvailable;
            menuItem.UpdatedAt = DateTime.UtcNow;

            await _menuItemRepository.UpdateAsync(menuItem);

            return (true, "Menu item availability updated successfully");
        }

        public async Task<MenuItemDto?> GetMenuItemByIdAsync(int menuItemId)
        {
            var menuItem = await _menuItemRepository.GetByIdAsync(menuItemId);
            if (menuItem == null) return null;

            return _mapper.Map<MenuItemDto>(menuItem);
        }

        public async Task<IEnumerable<MenuItemDto>> GetMenuItemsByRestaurantAsync(int restaurantId)
        {
            var items = await _menuItemRepository.GetByRestaurantIdAsync(restaurantId);
            return _mapper.Map<List<MenuItemDto>>(items);
        }

        public async Task<IEnumerable<MenuItemDto>> GetAvailableMenuItemsAsync(int restaurantId)
        {
            var items = await _menuItemRepository.GetAvailableItemsAsync(restaurantId);
            return _mapper.Map<List<MenuItemDto>>(items);
        }
    }
}
