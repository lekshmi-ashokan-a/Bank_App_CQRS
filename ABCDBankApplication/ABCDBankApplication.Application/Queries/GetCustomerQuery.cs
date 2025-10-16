using ABCDBankApplication.Application.Constants;
using ABCDBankApplication.Application.DTO;
using ABCDBankApplication.Application.Wrappers;
using ABCDBankApplication.Domain.Repository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCDBankApplication.Application.Queries
{
    
    public class GetCustomerQuery : IRequest<ApiResponse<List<CustomerDto>>>
    {
    }
    public class GetCustomerQueryHandler : IRequestHandler<GetCustomerQuery,ApiResponse<List<CustomerDto>>>
    {
        private readonly IMapper _mapper;
        private readonly ICustomerRepository _customerRepository;

        public GetCustomerQueryHandler(IMapper _mapper, ICustomerRepository _customerRepository)
        {
            this._mapper = _mapper;
            this._customerRepository = _customerRepository;
        }

        public async Task<ApiResponse<List<CustomerDto>>> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
        {
            //Query the database
            var customers = await _customerRepository.GetAllAsync();
            if (customers == null || !customers.Any())
            {
                return ApiResponse<List<CustomerDto>>.Fail("No customers found");
            }

            //Convert it into DTO
            var customerDetails = _mapper.Map<List<CustomerDto>>(customers);

            //return the list of Customerdto
            return ApiResponse<List<CustomerDto>>.Success(customerDetails);
        }

        
    }
}
