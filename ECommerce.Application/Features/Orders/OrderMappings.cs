
using ECommerce.Application.Features.Orders.AddNewOrder;
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Orders
{
    public static class OrderMappings
    {
        public static AddNewOrderResponse ToAddNewOrderResponse(this Order order)
        {
            return new AddNewOrderResponse(order.OrderId, order.OrderDate.ToShortDateString(),
                order.OrderStatus.ToString(), order.Amount, order.CustomerId);
        }

        public static GetOrderResponse ToGetOrderResponse(this Order order)
        {
            return new GetOrderResponse
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                OrderStatus = order.OrderStatus.ToString(),
                TotalAmount = order.Amount
            };
        }

        public static IEnumerable<GetOrderResponse> ToGetOrdersResponse(this IEnumerable<Order> orders)
        {
            var ordersResponse = orders.Select(order => new GetOrderResponse
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                OrderStatus = order.OrderStatus.ToString(),
                TotalAmount = order.Amount
            });

            return ordersResponse;
        }
    }
}