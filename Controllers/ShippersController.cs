using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShippersController : Controller
    {
        private readonly Mediator _mediator;

        public ShippersController(Mediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllShipper")]
        public async Task<List<ShippersModel>> GetAllShipper()
        {
            return await _mediator.GetALLShippers();
        }
        [HttpGet("GetShippersById")]
        public async Task<List<ShippersModel>> GetShippersById(int iShipperId)
        {
            List<ShippersModel> list = new List<ShippersModel>();

            return await _mediator.GetShippersById(iShipperId);
        }
    }
}
