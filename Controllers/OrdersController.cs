using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : Controller
    {


        private readonly Mediator _mediator;

        public OrdersController (Mediator mediator)
        {
            _mediator = mediator;
        }



        [HttpGet("GetAllOrder")]
        public async Task<List<OrdersModel>> GetAllOrder()
        {
            List<OrdersModel> list = new List<OrdersModel>();
            return await _mediator.GetAllOrders();
        }



        [HttpGet("GetOrderById")]

        public async Task<List<OrdersModel>> GetOrderById(int iOrderId)
        {
            List<OrdersModel> list = new List<OrdersModel>();
            return await _mediator.GetOrdersById(iOrderId);
        }
    }
}
