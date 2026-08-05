using AutoMapper;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.AddNewCustomer
{
    public class AddNewCustomerCommandHandler : IRequestHandler<AddNewCustomerCommand, Result<AddNewCustomerResponse>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AddNewCustomerCommandHandler(ICustomerRepository customerRepository, IUserRepository userRepository,
            IUnitOfWork unitOfWork, IMapper mapper)
        {
            this._customerRepository = customerRepository;
            this._userRepository = userRepository;
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        private async Task<Result<User>> CreateNewUser(AddNewCustomerCommand command)
        {
            var isEmailUsed = await _userRepository.DoesEmailExistAsync(command.Email);

            if (isEmailUsed)
                return Result<User>.Failure(UserErrors.EmailAlreadyUsed);

            var userDetails = _mapper.Map<UserDetails>(command);

            var createNewUserResult = User.Create(userDetails);

            if (createNewUserResult.IsFailure)
                return Result<User>.Failure(createNewUserResult.Error);

            var newUser = createNewUserResult.Value;

            return Result<User>.Success(newUser);
        }

        private Result<Customer> CreateNewCustomer(AddNewCustomerCommand command)
        {
            var customerDetails = _mapper.Map<CustomerDetails>(command);

            var createNewCustomerResult = Customer.Create(customerDetails);

            if (createNewCustomerResult.IsFailure)
                return Result<Customer>.Failure(createNewCustomerResult.Error);

            var customer = createNewCustomerResult.Value;

            return Result<Customer>.Success(customer);
        }

        public async Task<Result<AddNewCustomerResponse>> Handle(AddNewCustomerCommand request, CancellationToken cancellationToken)
        {
            var createNewUserResult = await CreateNewUser(request);

            if (createNewUserResult.IsFailure)
                return Result<AddNewCustomerResponse>.Failure(createNewUserResult.Error);

            var newUser = createNewUserResult.Value;

            var createNewCustomerResult = CreateNewCustomer(request);

            if (createNewCustomerResult.IsFailure)
                return Result<AddNewCustomerResponse>.Failure(createNewCustomerResult.Error);

            var newCustomer = createNewCustomerResult.Value;

            newCustomer.LinkToUser(newUser);

            _customerRepository.AddNewCustomer(newCustomer);

            await _unitOfWork.CommitChangesAsync();

            var addNewCustomerResponse = newCustomer.ToAddNewCustomerResponse(newUser.Email);

            return Result<AddNewCustomerResponse>.Success(addNewCustomerResponse);
        }
    }
}