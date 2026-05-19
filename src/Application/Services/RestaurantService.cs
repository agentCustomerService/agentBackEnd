using agentCS.Application.DTOs;
using agentCS.Domain.Entities;
using agentCS.Domain.Interfaces;
using AutoMapper;

namespace agentCS.Application.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;

        public RestaurantService(
            IRestaurantRepository restaurantRepository,
            IMapper mapper)
        {
            _restaurantRepository = restaurantRepository;
            _mapper = mapper;
        }

        public async Task<(bool Success, string Message, RestaurantDto? Data)> CreateRestaurantAsync(
            string ownerId, CreateRestaurantRequest request)
        {
            var restaurant = _mapper.Map<Restaurant>(request);
            restaurant.OwnerId = ownerId;
            restaurant.IsApproved = false;
            restaurant.IsActive = true;

            var createdRestaurant = await _restaurantRepository.AddAsync(restaurant);
            var restaurantDto = _mapper.Map<RestaurantDto>(createdRestaurant);

            return (true, "Restaurant created successfully. Awaiting admin approval.", restaurantDto);
        }

        public async Task<(bool Success, string Message, RestaurantDto? Data)> UpdateRestaurantAsync(
            int restaurantId, string ownerId, UpdateRestaurantRequest request)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
            if (restaurant == null)
                return (false, "Restaurant not found", null);

            if (restaurant.OwnerId != ownerId)
                return (false, "Unauthorized: You can only update your own restaurant", null);

            _mapper.Map(request, restaurant);
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _restaurantRepository.UpdateAsync(restaurant);
            var restaurantDto = _mapper.Map<RestaurantDto>(restaurant);

            return (true, "Restaurant updated successfully", restaurantDto);
        }

        public async Task<(bool Success, string Message)> ApproveRestaurantAsync(
            int restaurantId, bool isApproved)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
            if (restaurant == null)
                return (false, "Restaurant not found");

            restaurant.IsApproved = isApproved;
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _restaurantRepository.UpdateAsync(restaurant);
            var status = isApproved ? "approved" : "rejected";

            return (true, $"Restaurant {status} successfully");
        }

        public async Task<RestaurantDto?> GetRestaurantByIdAsync(int restaurantId)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
            if (restaurant == null) return null;

            return _mapper.Map<RestaurantDto>(restaurant);
        }

        public async Task<IEnumerable<RestaurantDto>> GetAllApprovedRestaurantsAsync()
        {
            var restaurants = await _restaurantRepository.GetApprovedAsync();
            return _mapper.Map<List<RestaurantDto>>(restaurants);
        }

        public async Task<IEnumerable<RestaurantDto>> GetRestaurantsByOwnerAsync(string ownerId)
        {
            var restaurants = await _restaurantRepository.GetByOwnerIdAsync(ownerId);
            return _mapper.Map<List<RestaurantDto>>(restaurants);
        }

        public async Task<(bool Success, string Message)> DeleteRestaurantAsync(
            int restaurantId, string ownerId)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
            if (restaurant == null)
                return (false, "Restaurant not found");

            if (restaurant.OwnerId != ownerId)
                return (false, "Unauthorized: You can only delete your own restaurant");

            restaurant.IsActive = false;
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _restaurantRepository.UpdateAsync(restaurant);

            return (true, "Restaurant deleted successfully");
        }
    }
}
