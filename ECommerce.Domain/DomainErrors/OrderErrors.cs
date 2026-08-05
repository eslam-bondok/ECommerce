
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.DomainErrors
{
    public static class OrderErrors
    {
        public static readonly Error InvalidId = new("Order.InvalidId", "Order Id is not valid", ErrorType.Validation);
        public static readonly Error NotFound = new("Order.NotFound", "The Order with the specified Id is not found.", ErrorType.NotFound);  
        public static readonly Error InvalidAmount = new("Order.InvalidAmount", "Order amount is not valid", ErrorType.Validation);
        
        #region Cancel Order Errors
        public static readonly Error CancelShippedOrDelivered = new("Order.ShippedOrDelivered", "Cannot cancel the order because It was shipped or delivered", ErrorType.Validation);
        public static readonly Error CancelACancelledOrder = new("Order.AlreadyCancelled", "Cannot cancel a cancelled order", ErrorType.Validation);
        #endregion

        #region Ship Order Errors
        public static readonly Error ShipOrDeliverCancelledOrder = new("Order.Cancelled", "Cannot ship or deliver a cancelled order", ErrorType.Validation);
        public static readonly Error ShipAShippedOrder = new("Order.ShipAShippedOrder", "Cannot ship a shipped Order", ErrorType.Validation);
        public static readonly Error ShipADeliveredOrder = new("Order.ShipDeliveredOrder", "Cannot ship the order because it was delivered", ErrorType.Validation);
        public static readonly Error ShipAPendingOrder = new("Order.ShipPendingOrder", "Cannot ship a pending order", ErrorType.Validation);
        #endregion

        #region Deliver Order Errors
        public static readonly Error DeliverAPendingOrder = new("Order.OrderStillPending", "Cannot deliver the order because It's still pending", ErrorType.Validation);
        public static readonly Error NotShippedOrder = new("Order.NotShippedOrder", "Cannot deliver the order because It's not shipped", ErrorType.Validation);
        public static readonly Error DeliverADeliveredOrder = new("Order.DeliverDeliveredOrder", "Cannot deliver the order because It's already delivered", ErrorType.Validation);
        #endregion

        #region Accept order Errors
        public static readonly Error AcceptACancelledOrder = new("Order.AcceptCancelledOrder", "Cannot accept the order because It's cancelled", ErrorType.Validation);
        public static readonly Error AcceptShippedOrDelivered = new("Order.AcceptShippedOrDelivered", "Cannot accept the order because It was shipped or delivered", ErrorType.Validation);
        public static readonly Error AcceptAnAcceptedOrder = new("Order.AcceptAnAcceptedOrder", "This order is already accepted", ErrorType.Validation);
        #endregion

        #region Add or Remove Items Errors
        public static readonly Error ModifyNotPendingOrder = new("Order.ModifyNotPendingOrder", "Cannot modify order because it's Cancelled, Accepted, or delivered.", ErrorType.Validation);
        #endregion

        public static readonly Error ItemNotFound = new("Order.ItemNotFound", "Order Item with the specified Id is not found", ErrorType.Validation);
        public static readonly Error EmptyCart = new("Order.EmptyCart", "This Customer doesn't have any items in the cart.", ErrorType.Validation);
    }
}