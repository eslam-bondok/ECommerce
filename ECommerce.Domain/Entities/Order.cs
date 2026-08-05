using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Enums;
using ECommerce.Domain.ISoftDeletableInterface;
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.Entities
{
    public class Order : ISoftDeletable
    {
        private List<OrderItem> _orderItems = new();
        public int OrderId { get; private set; }
        public DateTime OrderDate { get; private set; }
        public OrderStatus OrderStatus { get; private set; }
        public decimal Amount { get; private set; }
        public int CustomerId { get; private set; }
        public Customer Customer { get; private set; }
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems;
        public bool IsDeleted { get; set; }
        private Order() { }

        private Order(int customerId)
        {
            this.OrderDate = DateTime.Now;
            this.Amount = 0;
            this.CustomerId = customerId;
            this.OrderStatus = OrderStatus.Pending;
        }

        public static Result<Order> Create(int customerId)
        {
            if (customerId < 1)
                return Result<Order>.Failure(CustomerErrors.InvalidId);

            var order = new Order(customerId);

            return Result<Order>.Success(order);
        }

        public bool IsDelivered() => this.OrderStatus == OrderStatus.Delivered;
        public bool IsShipped() => this.OrderStatus == OrderStatus.Shipped;
        public bool IsCancelled() => this.OrderStatus == OrderStatus.Cancelled;
        public bool IsPending() => this.OrderStatus == OrderStatus.Pending;
        public bool IsAccepted() => this.OrderStatus == OrderStatus.Accepted;

        public Result Accept()
        {
            if (IsAccepted())
                return Result.Failure(OrderErrors.AcceptAnAcceptedOrder);

            if (IsCancelled())
                return Result.Failure(OrderErrors.AcceptACancelledOrder);

            if (IsShipped() || IsDelivered())
                return Result.Failure(OrderErrors.AcceptShippedOrDelivered);

            this.OrderStatus = OrderStatus.Accepted;

            return Result.Success();
        }

        public Result Cancel()
        {
            if (IsCancelled())
                return Result.Failure(OrderErrors.CancelACancelledOrder);

            if (IsShipped() || IsDelivered())
                return Result.Failure(OrderErrors.CancelShippedOrDelivered);

            this.OrderStatus = OrderStatus.Cancelled;

            return Result.Success();
        }

        public Result Ship()
        {
            if (IsPending())
                return Result.Failure(OrderErrors.ShipAPendingOrder);

            if (IsShipped())
                return Result.Failure(OrderErrors.ShipAShippedOrder);

            if (IsCancelled())
                return Result.Failure(OrderErrors.ShipOrDeliverCancelledOrder);

            if (IsDelivered())
                return Result.Failure(OrderErrors.ShipADeliveredOrder);

            this.OrderStatus = OrderStatus.Shipped;

            return Result.Success();
        }

        public Result Deliver()
        {
            if (IsDelivered())
                return Result.Failure(OrderErrors.DeliverADeliveredOrder);

            if (IsPending())
                return Result.Failure(OrderErrors.DeliverAPendingOrder);

            if (IsCancelled())
                return Result.Failure(OrderErrors.ShipOrDeliverCancelledOrder);

            if (!IsShipped())
                return Result.Failure(OrderErrors.NotShippedOrder);

            this.OrderStatus = OrderStatus.Delivered;

            return Result.Success();
        }

        private void RecalculateOrderAmount()
        {
            this.Amount = _orderItems.Sum(item => item.Price * item.Quantity);
        }

        public Result AddOrderItem(int productId, decimal unitPrice, int quantity)
        {
            if (!IsPending())
                return Result.Failure(OrderErrors.ModifyNotPendingOrder);

            var orderItem = _orderItems.FirstOrDefault(item => item.ProductId == productId);

            if (orderItem != null)
            {
                orderItem.Quantity += quantity;
            }
            else
            {
                _orderItems.Add(new OrderItem
                {
                    OrderId = this.OrderId,
                    ProductId = productId,
                    Quantity = quantity,
                    Price = unitPrice
                });
            }

            RecalculateOrderAmount();

            return Result.Success();
        }

        public Result RemoveOrderItem(int productId)
        {
            if (!IsPending())
                return Result.Failure(OrderErrors.ModifyNotPendingOrder);

            var orderItem = _orderItems.FirstOrDefault(item => item.ProductId == productId);

            if (orderItem == null)
                return Result.Failure(OrderErrors.ItemNotFound);

            orderItem.Product.IncreaseQuantity(orderItem.Quantity);

            var IsDeleted = _orderItems.Remove(orderItem);

            if (!IsDeleted)
                return Result.Failure(OrderErrors.ItemNotFound);

            RecalculateOrderAmount();

            return Result.Success();
        }

        public bool HasItems()
        {
            return this.OrderItems.Count > 0;
        }
    }
}