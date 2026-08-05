
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.ISoftDeletableInterface;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.DeleteCustomer
{
    public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, Result>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
       
        public DeleteCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
        {
            this._customerRepository = customerRepository;
            this._unitOfWork = unitOfWork;
        }

        private void RemoveCustomerInfo(Customer customer)
        {
            ((ISoftDeletable)customer).Delete();

            ((ISoftDeletable)customer.User).Delete();

            if (customer.Orders == null || !customer.Orders.Any())
                return;

            foreach (var order in customer.Orders)
            {
                ((ISoftDeletable)order).Delete();

                foreach (var orderItem in order.OrderItems)
                    ((ISoftDeletable)orderItem).Delete();
            }
        }

        public async Task<Result> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(request.CustomerId);

            if (customer == null)
                return Result.Failure(CustomerErrors.CustomerNotFound);

            RemoveCustomerInfo(customer);

            await _unitOfWork.CommitChangesAsync();

            return Result.Success();
        }
    }
}