using ABCDBankApplication.Application.Commands;
using ABCDBankApplication.Application.DTO;
using ABCDBankApplication.Application.Queries;
using ABCDBankApplication.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ABCDBankApplication.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CustomerController(IMediator mediator)
        {
            this._mediator = mediator;
        }
        // GET: api/<CustomerController>
        [HttpGet]
        public async Task<ApiResponse<List<CustomerDto>>> Get()
        {
            var customers = await _mediator.Send(new GetCustomerQuery());
            return customers;
        }

        // GET api/<CustomerController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CustomerController>
        [HttpPost]
        public async Task<ApiResponse<CustomerDto>> CreateCustomer([FromBody] CreateCustomerCommand command)
        {
            var newCustomer = await _mediator.Send(command);
            return newCustomer;
        }

        // PUT api/<CustomerController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CustomerController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
