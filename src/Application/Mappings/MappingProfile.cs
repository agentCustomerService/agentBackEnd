using agentCS.Application.DTOs;
using agentCS.Domain.Entities;
using AutoMapper;

namespace agentCS.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Roles, opt => opt.Ignore());

            // Restaurant mappings
            CreateMap<Restaurant, RestaurantDto>()
                .ForMember(dest => dest.OwnerEmail, opt => opt.MapFrom(src => src.Owner.Email));

            CreateMap<CreateRestaurantRequest, Restaurant>();
            CreateMap<UpdateRestaurantRequest, Restaurant>();

            // MenuItem mappings
            CreateMap<MenuItem, MenuItemDto>()
                .ForMember(dest => dest.RestaurantName, opt => opt.MapFrom(src => src.Restaurant.Name))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.ToString()));

            CreateMap<CreateMenuItemRequest, MenuItem>();
            CreateMap<UpdateMenuItemRequest, MenuItem>();

            // Order mappings
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.MenuItemName, opt => opt.MapFrom(src => src.MenuItem.Name));

            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.CustomerEmail, opt => opt.MapFrom(src => src.Customer.Email))
                .ForMember(dest => dest.RestaurantName, opt => opt.MapFrom(src => src.Restaurant.Name))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems))
                .ForMember(dest => dest.Payment, opt => opt.MapFrom(src => src.Payment));

            CreateMap<CreateOrderRequest, Order>();
            CreateMap<CreateOrderItemRequest, OrderItem>();
        }
    }
}
