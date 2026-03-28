using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderDetailsController : Controller
    {


        private readonly Mediator _mediator;

        public OrderDetailsController (Mediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("GetAllOrderDetails")]
        public async Task<List<OrderDetailsModel>> GetAllOrderDetails()
        {
            List<OrderDetailsModel> list = new List<OrderDetailsModel>();
            return await _mediator.GetAllOrderDetails();
        }





        [HttpGet("GetOrderDetailsById")]

        public async Task<List<OrderDetailsModel>> GetOrderDetailsById(int iOrderDetailsId)
        {
            List<OrderDetailsModel> list = new List<OrderDetailsModel>();
            return await _mediator.GetOrderDetailsById(iOrderDetailsId);
        }
    }
}
