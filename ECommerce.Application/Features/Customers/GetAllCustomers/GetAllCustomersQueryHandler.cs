
using ECommerce.Application.Features.Customers.GetCustomer;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.GetAllCustomers
{
    public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, Result<IEnumerable<GetCustomerResponse>>>
    {
        private readonly ICustomerRepository _customerRepository;

        public GetAllCustomersQueryHandler(ICustomerRepository customerRepository)
        {
            this._customerRepository = customerRepository;
        }

        public async Task<Result<IEnumerable<GetCustomerResponse>>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            var customers = await _customerRepository.GetAllCustomersAsync();

            var getAllCustomersResponse = customers.ToGetAllCustomersResponse();

            return Result<IEnumerable<GetCustomerResponse>>.Success(getAllCustomersResponse);
        }
    }
}