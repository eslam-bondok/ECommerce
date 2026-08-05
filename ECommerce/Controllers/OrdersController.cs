
using ECommerce.Application.Features.Orders.AcceptOrder;
using ECommerce.Application.Features.Orders.AddINewItem;
using ECommerce.Application.Features.Orders.AddNewOrder;
using ECommerce.Application.Features.Orders.CancelOrder;
using ECommerce.Application.Features.Orders.DeliverOrder;
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Application.Features.Orders.GetOrdersByCustomer;
using ECommerce.Application.Features.Orders.GetOrdersByCustomerAndStatus;
using ECommerce.Application.Features.Orders.GetOrdersByStatus;
using ECommerce.Application.Features.Orders.RemoveItem;
using ECommerce.Application.Features.Orders.ShipOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("[Controller]")]
    public class OrdersController : BaseController
    {
        private readonly ISender _sender;

        public OrdersController(ISender sender)
        {
            this._sender = sender;
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("CreateOrder/{customerId}", Name = "AddNewOrder")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AddNewOrderResponse>> AddNewOrder(int customerId)
        {
            var response = await _sender.Send(new AddNewOrderCommand(customerId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return CreatedAtRoute("GetOrderById", new { orderId = response.Value.OrderId }, response.Value);
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("{orderId}", Name = "GetOrderById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GetOrderResponse>> GetOrderById(int orderId)
        {
            var response = await _sender.Send(new GetOrderQuery(orderId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Customer")]
        [HttpPut("AddNewItem", Name = "AddNewItem")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AddNewItem(AddNewItemCommand command)
        {
            var response = await _sender.Send(command);

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Customer")]
        [HttpDelete("RemoveItem", Name = "RemoveItem")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> RemoveItem(RemoveItemCommand command)
        {
            var response = await _sender.Send(command);

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Accept/{orderId}", Name = "AcceptOrder")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AcceptOrder(int orderId)
        {
            var response = await _sender.Send(new AcceptOrderCommand(orderId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Cancel/{orderId}", Name = "CancelOrder")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CancelOrder(int orderId)
        {
            var response = await _sender.Send(new CancelOrderCommand(orderId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Ship/{orderId}", Name = "ShipOrder")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ShipOrder(int orderId)
        {
            var response = await _sender.Send(new ShipOrderCommand(orderId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Deliver/{orderId}", Name = "DeliverOrder")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeliverOrder(int orderId)
        {
            var response = await _sender.Send(new DeliverOrderCommand(orderId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("All", Name = "GetAllOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetAllOrders()
        {
            var response = await _sender.Send(new GetAllOrdersQuery());

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Customer,Admin")]
        [HttpGet("All/Customer/{customerId}", Name = "GetOrdersByCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetOrdersByCustomer(int customerId)
        {
            var response = await _sender.Send(new GetOrdersByCustomerQuery(customerId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("All/Pending", Name = "GetAllPendingOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetAllPendingOrders()
        {
            var response = await _sender.Send(new GetOrdersByStatusQuery(Domain.Enums.OrderStatus.Pending));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("All/Cancelld", Name = "GetAllCancelledOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetAllCancelledOrders()
        {
            var response = await _sender.Send(new GetOrdersByStatusQuery(Domain.Enums.OrderStatus.Cancelled));
            
            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("All/Accepted", Name = "GetAllAcceptedOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetAllAcceptedOrders()
        {
            var response = await _sender.Send(new GetOrdersByStatusQuery(Domain.Enums.OrderStatus.Accepted));

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("All/Shipped", Name = "GetAllShippedOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetAllShippedOrders()
        {
            var response = await _sender.Send(new GetOrdersByStatusQuery(Domain.Enums.OrderStatus.Shipped));

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("All/Delivered", Name = "GetAllDeliveredOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetAllDeliveredOrders()
        {
            var response = await _sender.Send(new GetOrdersByStatusQuery(Domain.Enums.OrderStatus.Delivered));

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("Pending/Customer/{customerId}", Name = "GetPendingOrdersByCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetPendingOrdersByCustomer(int customerId)
        {
            var response = await _sender.Send(new GetOrdersByCustomerAndStatusQuery(customerId, Domain.Enums.OrderStatus.Pending));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("Cancelled/Customer/{customerId}", Name = "GetCancelledOrdersByCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetCancelledOrdersByCustomer(int customerId)
        {
            var response = await _sender.Send(new GetOrdersByCustomerAndStatusQuery(customerId, Domain.Enums.OrderStatus.Cancelled));

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("Accepted/Customer/{customerId}", Name = "GetAcceptedOrdersByCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetAcceptedOrdersByCustomer(int customerId)
        {
            var response = await _sender.Send(new GetOrdersByCustomerAndStatusQuery(customerId, Domain.Enums.OrderStatus.Accepted));

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("Shipped/Customer/{customerId}", Name = "GetShippedOrdersByCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetShippedOrdersByCustomer(int customerId)
        {
            var response = await _sender.Send(new GetOrdersByCustomerAndStatusQuery(customerId, Domain.Enums.OrderStatus.Shipped));

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("Delivered/Customer/{customerId}", Name = "GetDeliveredOrdersByCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetOrderResponse>>> GetDeliveredOrdersByCustomer(int customerId)
        {
            var response = await _sender.Send(new GetOrdersByCustomerAndStatusQuery(customerId, Domain.Enums.OrderStatus.Delivered));

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }
    }
}