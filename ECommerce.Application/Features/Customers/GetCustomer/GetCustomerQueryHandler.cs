
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.GetCustomer
{
    public class GetCustomerQueryHandler : IRequestHandler<GetCustomerQuery, Result<GetCustomerResponse>>
    {
        private readonly ICustomerRepository _customerRepository;

        public GetCustomerQueryHandler(ICustomerRepository customerRepository)
        {
            this._customerRepository = customerRepository;
        }

        public async Task<Result<GetCustomerResponse>> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(request.CustomerId);

            if (customer == null)
                return Result<GetCustomerResponse>.Failure(CustomerErrors.CustomerNotFound);

            var customerResponse = customer.ToGetCustomerResponse(customer.User.Email);

            return Result<GetCustomerResponse>.Success(customerResponse);
        }
    }
}