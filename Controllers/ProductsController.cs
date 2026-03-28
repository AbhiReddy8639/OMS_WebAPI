using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : Controller
    {


        private readonly Mediator _mediator;

        public ProductsController (Mediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("GetAllProduct")]
        public async Task<List<ProductsModel>> GetAllProduct()
        {
            List<ProductsModel> list = new List<ProductsModel>();
            return await _mediator.GetAllProducts();
        }



        [HttpGet("GetProductById")]
        public async Task<List<ProductsModel>> GetProductById(int iProductId)
        {
            List<ProductsModel> list = new List<ProductsModel>();
            return await _mediator.GetProductsById(iProductId);
        }
    }
}
