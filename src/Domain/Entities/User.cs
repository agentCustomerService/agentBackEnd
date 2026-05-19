using Microsoft.AspNetCore.Identity;

namespace agentCS.Domain.Entities
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<Restaurant> OwnedRestaurants { get; set; } = new List<Restaurant>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
