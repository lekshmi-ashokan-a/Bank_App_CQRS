using ABCDBankApplication.Application.Commands;
using ABCDBankApplication.Application.DTO;
using ABCDBankApplication.Domain.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCDBankApplication.Application.Mapping_Profiles
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<CustomerDto,Customer>().ReverseMap();
            CreateMap<CreateCustomerCommand, Customer>();
        }
    }
}
