using ABCDBankApplication.Application.DTO;
using ABCDBankApplication.Application.Wrappers;
using ABCDBankApplication.Domain.Entities;
using ABCDBankApplication.Domain.Repository;
using ABCDBankApplication.Infrastructure;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCDBankApplication.Application.Commands
{
    public class CreateCustomerCommand : IRequest<ApiResponse<CustomerDto>>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string AdharNo { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string Address { get; set; }
    }
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, ApiResponse<CustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CreateCustomerCommandHandler(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<CustomerDto>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = _mapper.Map<Customer>(request);

            var savedCustomer = await _customerRepository.CreateAsync(customer);

            var dto = _mapper.Map<CustomerDto>(savedCustomer);
            return ApiResponse<CustomerDto>.Created(dto, "Customer created successfully");
        }
    }
}
