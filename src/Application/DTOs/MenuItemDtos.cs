using agentCS.Domain.Enums;

namespace agentCS.Application.DTOs
{
    public class CreateMenuItemRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MenuItemCategory Category { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;
    }

    public class UpdateMenuItemRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MenuItemCategory Category { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class UpdateMenuItemAvailabilityRequest
    {
        public bool IsAvailable { get; set; }
    }

    public class MenuItemDto
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
