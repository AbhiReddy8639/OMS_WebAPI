using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : Controller
    {


        private readonly Mediator _mediator;

        public CustomersController(Mediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("GetAllCustomer")]
        public async Task<List<CustomersModel>> GetAllCustomer()
        {
            List<CustomersModel> list = new List<CustomersModel>();
            return await _mediator.GetAllCustomers();
        }




        [HttpGet("GetCustomerById")]

        public async Task<List<CustomersModel>> GetCustomerById(int iCustomerId)
        {
            List<CustomersModel> list = new List<CustomersModel>();
            return await _mediator.GetCustomersById(iCustomerId);
        }

    }
}
