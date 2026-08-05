
namespace ECommerce.Application.Features.Orders.AddNewOrder
{
    public record AddNewOrderResponse(int OrderId, string OrderDate, string OrderStatus, decimal TotalAmount,
        int CustomerId)
    {

    }
}