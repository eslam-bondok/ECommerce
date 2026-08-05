
using AutoMapper;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.UpdateCustomer
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, Result>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateCustomerCommandHandler(ICustomerRepository customerRepository, IUserRepository userRepository,
            IUnitOfWork unitOfWork, IMapper mapper)
        {
            this._customerRepository = customerRepository;
            this._userRepository = userRepository;
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        private async Task<Result<Customer>> GetCustomer(int customerId)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(customerId);

            if (customer == null)
                return Result<Customer>.Failure(CustomerErrors.CustomerNotFound);

            return Result<Customer>.Success(customer);
        }

        private async Task<Result> UpdateUserData(Customer customer, UpdateCustomerCommand command)
        {
            var isEmailUsed = await _userRepository.DoesEmailExistExceptUserAsync(command.Email, customer.UserId);

            if (isEmailUsed)
                return Result.Failure(UserErrors.EmailAlreadyUsed);

            var userDetails = _mapper.Map<UserDetails>(command);

            var updateResult = customer.User.Update(userDetails);

            if (updateResult.IsFailure)
                return Result.Failure(updateResult.Error);

            return Result.Success();
        }

        private Result UpdateCustomerData(Customer customer, UpdateCustomerCommand command)
        {
            var customerDetails = _mapper.Map<CustomerDetails>(command);

            var updateResult = customer.Update(customerDetails);

            if (updateResult.IsFailure)
                return Result.Failure(updateResult.Error);

            return Result.Success();
        }

        public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var getCustomerResult = await GetCustomer(request.CustomerId);

            if (getCustomerResult.IsFailure)
                return Result.Failure(getCustomerResult.Error);

            var customer = getCustomerResult.Value;

            var updateUserResult = await UpdateUserData(customer, request);

            if (updateUserResult.IsFailure)
                return Result.Failure(updateUserResult.Error);

            var updateCustomerResult = UpdateCustomerData(customer, request);

            if (updateCustomerResult.IsFailure)
                return Result.Failure(updateCustomerResult.Error);

            _customerRepository.UpdateCustomer(customer);

            await _unitOfWork.CommitChangesAsync();

            return Result.Success();
        }
    }
}