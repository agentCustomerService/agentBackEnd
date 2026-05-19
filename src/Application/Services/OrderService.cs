using agentCS.Application.DTOs;
using agentCS.Domain.Entities;
using agentCS.Domain.Enums;
using agentCS.Domain.Interfaces;
using AutoMapper;

namespace agentCS.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orderRepository,
            IMenuItemRepository menuItemRepository,
            IRestaurantRepository restaurantRepository,
            IPaymentRepository paymentRepository,
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _menuItemRepository = menuItemRepository;
            _restaurantRepository = restaurantRepository;
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        public async Task<(bool Success, string Message, OrderDto? Data)> PlaceOrderAsync(
            string customerId, CreateOrderRequest request)
        {
            // Validate restaurant exists and is approved
            var restaurant = await _restaurantRepository.GetByIdAsync(request.RestaurantId);
            if (restaurant == null || !restaurant.IsApproved)
                return (false, "Restaurant not found or not approved", null);

            // Validate items
            if (request.Items == null || request.Items.Count == 0)
                return (false, "Order must contain at least one item", null);

            decimal totalPrice = 0;
            var orderItems = new List<OrderItem>();

            foreach (var requestItem in request.Items)
            {
                var menuItem = await _menuItemRepository.GetByIdAsync(requestItem.MenuItemId);
                if (menuItem == null || !menuItem.IsAvailable)
                    return (false, $"Menu item {requestItem.MenuItemId} not found or not available", null);

                if (menuItem.RestaurantId != request.RestaurantId)
                    return (false, "Menu item does not belong to the selected restaurant", null);

                if (requestItem.Quantity <= 0)
                    return (false, "Item quantity must be greater than 0", null);

                var lineTotal = menuItem.Price * requestItem.Quantity;
                totalPrice += lineTotal;

                orderItems.Add(new OrderItem
                {
                    MenuItemId = requestItem.MenuItemId,
                    Quantity = requestItem.Quantity,
                    UnitPrice = menuItem.Price,
                    LineTotal = lineTotal
                });
            }

            // Create order
            var order = new Order
            {
                CustomerId = customerId,
                RestaurantId = request.RestaurantId,
                Status = OrderStatus.Pending,
                TotalPrice = totalPrice,
                Notes = request.Notes,
                OrderDate = DateTime.UtcNow
            };

            // Add items to order
            foreach (var item in orderItems)
            {
                order.OrderItems.Add(item);
            }

            var createdOrder = await _orderRepository.AddAsync(order);

            var payment = new Payment
            {
                OrderId = createdOrder.Id,
                UserId = customerId,
                Amount = totalPrice,
                Currency = "USD",
                Status = PaymentStatus.Pending,
                PaymentMethod = "Unspecified",
                TransactionReference = string.Empty,
                CreatedAt = DateTime.UtcNow
            };

            await _paymentRepository.AddAsync(payment);
            createdOrder.Payment = payment;

            var orderDto = _mapper.Map<OrderDto>(createdOrder);

            return (true, "Order placed successfully", orderDto);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId)
        {
            var order = await _orderRepository.GetWithItemsAsync(orderId);
            if (order == null) return null;

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(string customerId)
        {
            var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
            return _mapper.Map<List<OrderDto>>(orders);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByRestaurantAsync(
            int restaurantId, string ownerId)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
            if (restaurant == null || restaurant.OwnerId != ownerId)
                return new List<OrderDto>();

            var orders = await _orderRepository.GetByRestaurantIdAsync(restaurantId);
            return _mapper.Map<List<OrderDto>>(orders);
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            var orderDtos = new List<OrderDto>();

            foreach (var order in orders)
            {
                var fullOrder = await _orderRepository.GetWithItemsAsync(order.Id);
                if (fullOrder != null)
                {
                    orderDtos.Add(_mapper.Map<OrderDto>(fullOrder));
                }
            }

            return orderDtos;
        }

        public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(
            int orderId, string ownerId, UpdateOrderStatusRequest request)
        {
            var order = await _orderRepository.GetWithItemsAsync(orderId);
            if (order == null)
                return (false, "Order not found");

            var restaurant = await _restaurantRepository.GetByIdAsync(order.RestaurantId);
            if (restaurant == null || restaurant.OwnerId != ownerId)
                return (false, "Unauthorized: You can only update orders for your restaurant");

            // Validate status transition
            var validTransitions = new Dictionary<OrderStatus, List<OrderStatus>>
            {
                { OrderStatus.Pending, new List<OrderStatus> { OrderStatus.Accepted, OrderStatus.Cancelled } },
                { OrderStatus.Accepted, new List<OrderStatus> { OrderStatus.Preparing, OrderStatus.Cancelled } },
                { OrderStatus.Preparing, new List<OrderStatus> { OrderStatus.Ready, OrderStatus.Cancelled } },
                { OrderStatus.Ready, new List<OrderStatus> { OrderStatus.OutForDelivery } },
                { OrderStatus.OutForDelivery, new List<OrderStatus> { OrderStatus.Delivered } }
            };

            if (validTransitions.ContainsKey(order.Status))
            {
                if (!validTransitions[order.Status].Contains(request.NewStatus))
                    return (false, $"Invalid status transition from {order.Status} to {request.NewStatus}");
            }
            else
            {
                return (false, "Order status cannot be updated");
            }

            order.Status = request.NewStatus;
            order.UpdatedDate = DateTime.UtcNow;

            await _orderRepository.UpdateAsync(order);

            return (true, $"Order status updated to {request.NewStatus}");
        }

        public async Task<(bool Success, string Message)> CancelOrderAsync(
            int orderId, string customerId)
        {
            var order = await _orderRepository.GetWithItemsAsync(orderId);
            if (order == null)
                return (false, "Order not found");

            if (order.CustomerId != customerId)
                return (false, "Unauthorized: You can only cancel your own orders");

            if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Accepted)
                return (false, "Order cannot be cancelled in its current status");

            order.Status = OrderStatus.Cancelled;
            order.UpdatedDate = DateTime.UtcNow;

            if (order.Payment != null && order.Payment.Status == PaymentStatus.Pending)
            {
                order.Payment.Status = PaymentStatus.Failed;
                order.Payment.UpdatedAt = DateTime.UtcNow;
                await _paymentRepository.UpdateAsync(order.Payment);
            }

            await _orderRepository.UpdateAsync(order);

            return (true, "Order cancelled successfully");
        }
    }
}
